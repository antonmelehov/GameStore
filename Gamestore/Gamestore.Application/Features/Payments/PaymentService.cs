using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Integration;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Payments.Dto;
using Gamestore.Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gamestore.Application.Features.Payments;

public sealed class PaymentService(
    IUnitOfWork uow,
    IPaymentGatewayClient gatewayClient,
    ICurrentUser currentUser,
    IOptions<PaymentOptions> paymentOptions,
    IOrderNotificationService orderNotifications,
    ILogger<PaymentService> logger) : IPaymentService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IPaymentGatewayClient _gatewayClient = gatewayClient;
    private readonly PaymentOptions _paymentOptions = paymentOptions.Value;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IOrderNotificationService _orderNotifications = orderNotifications;
    private readonly ILogger<PaymentService> _logger = logger;

    private Guid CustomerId => _currentUser.UserId ?? throw new UnauthorizedAccessException("User is not authenticated.");

    public Task<PaymentMethodResponse> GetPaymentMethodsAsync(CancellationToken ct = default)
    {
        var methodsFromConfig = _paymentOptions.Methods;

        List<PaymentMethodDto> methods = methodsFromConfig is { Count: > 0 }
            ? [
                .. methodsFromConfig.Select(m => new PaymentMethodDto
                {
                    Title = m.Title,
                    Description = m.Description,
                    ImageUrl = m.ImageUrl,
                })
            ]
            : [
                new PaymentMethodDto
                {
                    Title = "Bank",
                    Description = "Pay using a bank invoice.",
                    ImageUrl = string.Empty,
                },
                new PaymentMethodDto
                {
                    Title = "IBox terminal",
                    Description = "Pay using IBox terminal via payment microservice.",
                    ImageUrl = string.Empty,
                },
                new PaymentMethodDto
                {
                    Title = "Visa",
                    Description = "Pay with Visa card via payment microservice.",
                    ImageUrl = string.Empty,
                }
            ];
        var response = new PaymentMethodResponse
        {
            PaymentMethods = methods,
        };

        return Task.FromResult(response);
    }

    public async Task<BankInvoiceResponse> PayByBankAsync(CancellationToken ct = default)
    {
        var order = await GetOpenCartOrThrowAsync(ct);
        var sum = CalculateOrderSum(order);

        var now = DateTime.UtcNow;
        var validUntil = now.AddDays(_paymentOptions.BankInvoiceValidityDays);

        await MarkOrderPaidAndDecreaseStockAsync(order, ct);

        return new BankInvoiceResponse
        {
            UserId = CustomerId,
            OrderId = order.Id,
            CreationDate = now,
            ValidUntil = validUntil,
            Sum = sum,
        };
    }

    public async Task<IBoxPaymentResponse> PayByIBoxAsync(CancellationToken ct = default)
    {
        var order = await GetOpenCartOrThrowAsync(ct);
        var sum = CalculateOrderSum(order);

        var maxAttempts = _paymentOptions.MaxRetries;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                var response = await _gatewayClient.PayByIBoxAsync(CustomerId, order.Id, sum, ct);

                await MarkOrderPaidAndDecreaseStockAsync(order, ct);

                return response;
            }
            catch (Exception ex)
            {
                if (attempt < maxAttempts)
                {
                    continue;
                }

                order.Status = OrderStatus.Cancelled;
                order.Date = DateTime.UtcNow;

                await _uow.SaveChangesAsync(ct);
                await NotifyOrderStatusChangedSafeAsync(order, ct);

                throw new InvalidOperationException("IBox payment failed.", ex);
            }
        }

        throw new InvalidOperationException("IBox payment failed.");
    }

    public async Task PayByVisaAsync(VisaPaymentModel model, CancellationToken ct = default)
    {
        var order = await GetOpenCartOrThrowAsync(ct);
        var sum = CalculateOrderSum(order);

        var maxAttempts = _paymentOptions.MaxRetries;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await _gatewayClient.PayByVisaAsync(model, sum, ct);

                await MarkOrderPaidAndDecreaseStockAsync(order, ct);

                return;
            }
            catch (Exception ex)
            {
                if (attempt < maxAttempts)
                {
                    continue;
                }

                order.Status = OrderStatus.Cancelled;
                order.Date = DateTime.UtcNow;

                await _uow.SaveChangesAsync(ct);
                await NotifyOrderStatusChangedSafeAsync(order, ct);

                throw new InvalidOperationException("Visa payment failed.", ex);
            }
        }
    }

    public async Task<PaymentExecutionResult> ProcessPaymentAsync(PaymentRequest request, CancellationToken ct = default)
    {
        switch (request.Method)
        {
            case "Bank":
                {
                    var invoice = await PayByBankAsync(ct);

                    return new PaymentExecutionResult
                    {
                        StatusCode = 200,
                        Body = invoice,
                    };
                }

            case "IBox terminal":
                {
                    var response = await PayByIBoxAsync(ct);

                    return new PaymentExecutionResult
                    {
                        StatusCode = 200,
                        Body = response,
                    };
                }

            case "Visa":
                {
                    if (request.Model is null)
                    {
                        throw new ArgumentException("Model is required for Visa payment.", nameof(request));
                    }

                    await PayByVisaAsync(request.Model, ct);

                    return new PaymentExecutionResult
                    {
                        StatusCode = 204,
                        Body = null,
                    };
                }

            default:
                throw new ArgumentException("Payment method is not supported.", nameof(request));
        }
    }

    private async Task<Order> GetOpenCartOrThrowAsync(CancellationToken ct)
    {
        var order = await _uow.Orders.GetOpenCartWithDetailsByCustomerAsync(CustomerId, ct);

        if (order is null || order.OrderGames.Count == 0)
        {
            throw new InvalidOperationException("Cart is empty.");
        }

        return order;
    }

    private static decimal CalculateOrderSum(Order order)
    {
        return order.OrderGames.Sum(og =>
        {
            var discountPercent = og.Discount ?? 0;
            var discountedPrice = og.Price * (100 - discountPercent) / 100m;
            return discountedPrice * og.Quantity;
        });
    }

    private async Task MarkOrderPaidAndDecreaseStockAsync(Order order, CancellationToken ct)
    {
        foreach (var d in order.OrderGames)
        {
            var ok = await _uow.Games.TryDecreaseStockAsync(d.ProductId, d.Quantity, ct);
            if (!ok)
            {
                throw new InvalidOperationException("Not enough stock.");
            }
        }

        order.Status = OrderStatus.Paid;
        order.Date = DateTime.UtcNow;

        await _uow.SaveChangesAsync(ct);
        await NotifyOrderStatusChangedSafeAsync(order, ct);
    }

    private async Task NotifyOrderStatusChangedSafeAsync(Order order, CancellationToken ct)
    {
        try
        {
            await _orderNotifications.NotifyOrderStatusChangedAsync(order, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to process order status change notifications for order {OrderId} with status {OrderStatus}.",
                order.Id,
                order.Status);
        }
    }
}