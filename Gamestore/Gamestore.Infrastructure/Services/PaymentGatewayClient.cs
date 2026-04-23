using System.Net.Http.Json;
using Gamestore.Application.Abstractions.Integration;
using Gamestore.Application.Features.Payments.Dto;
using Gamestore.Infrastructure.Integration.Payments.Dto;

namespace Gamestore.Infrastructure.Services;

public sealed class PaymentGatewayClient(HttpClient httpClient) : IPaymentGatewayClient
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<IBoxPaymentResponse> PayByIBoxAsync(Guid userId, Guid orderId, decimal sum, CancellationToken ct = default)
    {
        var request = new IBoxPaymentRequestDto
        {
            TransactionAmount = sum,
            AccountNumber = userId.ToString(),
            InvoiceNumber = orderId.ToString(),
        };

        using var response = await _httpClient.PostAsJsonAsync("/api/payments/ibox", request, ct);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"IBox payment failed with status code {(int)response.StatusCode}.");
        }

        return new IBoxPaymentResponse
        {
            UserId = userId,
            OrderId = orderId,
            PaymentDate = DateTime.UtcNow,
            Sum = sum,
        };
    }

    public async Task PayByVisaAsync(VisaPaymentModel model, decimal sum, CancellationToken ct = default)
    {
        var request = new VisaPaymentRequestDto
        {
            TransactionAmount = sum,
            CardHolderName = model.Holder,
            CardNumber = model.CardNumber,
            ExpirationMonth = model.MonthExpire,
            ExpirationYear = model.YearExpire,
            Cvv = model.Cvv2,
        };

        using var response = await _httpClient.PostAsJsonAsync("/api/payments/visa", request, ct);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"Visa payment failed with status code {(int)response.StatusCode}.");
        }
    }
}
