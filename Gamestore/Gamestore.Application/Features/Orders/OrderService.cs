using AutoMapper;
using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Orders.Dto;
using Gamestore.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Gamestore.Application.Features.Orders;

public sealed class OrderService(
    IUnitOfWork uow,
    IMapper mapper,
    IOrderServiceValidator validator,
    ICurrentUser currentUser,
    IOrderNotificationService orderNotifications,
    ILogger<OrderService> logger) : IOrderService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IMapper _mapper = mapper;
    private readonly IOrderServiceValidator _validator = validator;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IOrderNotificationService _orderNotifications = orderNotifications;
    private readonly ILogger<OrderService> _logger = logger;

    private static readonly TimeSpan HistoryWindow = TimeSpan.FromDays(30);

    public async Task AddGameToCartAsync(string gameKey, CancellationToken ct = default)
    {
        _validator.ValidateGameKeyIsNotNullOrWhiteSpace(gameKey);

        var customerId = GetCustomerIdOrThrow();

        var game = await _validator.GetGameByKeyOrThrowAsync(gameKey, ct);

        var order = await _uow.Orders.GetOpenCartWithDetailsByCustomerAsync(customerId, ct);

        if (order is null)
        {
            order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                Status = OrderStatus.Open,
            };

            await _uow.Orders.AddAsync(order, ct);
        }

        var item = order.OrderGames.FirstOrDefault(x => x.ProductId == game.Id);

        if (item is null)
        {
            item = new OrderGame
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = game.Id,
                Price = game.Price,
                Quantity = 1,
                Discount = game.Discount,
            };

            await _validator.ValidateEnoughStockAsync(game, item.Quantity, ct);

            await _uow.Orders.AddDetailAsync(item, ct);
        }
        else
        {
            var newQuantity = item.Quantity + 1;
            await _validator.ValidateEnoughStockAsync(game, newQuantity, ct);
            item.Quantity = newQuantity;
        }

        await _uow.SaveChangesAsync(ct);
    }

    public async Task RemoveGameFromCartAsync(string gameKey, CancellationToken ct = default)
    {
        _validator.ValidateGameKeyIsNotNullOrWhiteSpace(gameKey);

        var customerId = GetCustomerIdOrThrow();

        var game = await _validator.GetGameByKeyOrThrowAsync(gameKey, ct);

        var order = await _validator.GetOpenCartWithDetailsOrThrowAsync(customerId, ct);

        var item = _validator.GetOrderItemOrThrow(order, game, gameKey);

        order.OrderGames.Remove(item);

        if (order.OrderGames.Count == 0)
        {
            await _uow.Orders.RemoveAsync(order, ct);
        }

        await _uow.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<OrderItemResponse>> GetCartAsync(CancellationToken ct = default)
    {
        var customerId = GetCustomerIdOrThrow();

        var order = await _uow.Orders.GetOpenCartWithDetailsByCustomerAsync(customerId, ct);

        if (order is null || order.OrderGames.Count == 0)
        {
            return [];
        }

        return
        [
            .. order.OrderGames.Select(og => new OrderItemResponse
            {
                Id = og.Id,
                ProductId = og.ProductId,
                Price = og.Price,
                Quantity = og.Quantity,
                Discount = og.Discount ?? 0,
            })
        ];
    }

    public async Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(CancellationToken ct = default)
    {
        var cutoff = GetHistoryCutoffUtc();
        var orders = await _uow.Orders.GetPaidAndCancelledHistoryAsync(cutoff, ct);

        return [.. orders.Select(_mapper.Map<OrderResponse>)];
    }

    public async Task<OrderResponse> GetOrderAsync(Guid id, CancellationToken ct = default)
    {
        var customerId = GetCustomerIdOrThrow();

        var order = await _uow.Orders.GetByIdAsync(id, ct)
                    ?? throw new KeyNotFoundException($"Order with id '{id}' not found.");

        _validator.ValidateOrderAccessible(order, customerId);

        return _mapper.Map<OrderResponse>(order);
    }

    public async Task<IReadOnlyList<OrderItemResponse>> GetOrderDetailsAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _validator.GetOrderWithDetailsOrThrowAsync(id, ct);

        return
        [
            .. order.OrderGames.Select(og => new OrderItemResponse
            {
                Id = og.Id,
                ProductId = og.ProductId,
                Price = og.Price,
                Quantity = og.Quantity,
                Discount = og.Discount ?? 0,
            })
        ];
    }

    public async Task AddOrderDetailAsync(Guid orderId, string gameKey, CancellationToken ct = default)
    {
        _validator.ValidateGameKeyIsNotNullOrWhiteSpace(gameKey);

        var game = await _validator.GetGameByKeyOrThrowAsync(gameKey, ct);

        var order = await _uow.Orders.GetByIdWithDetailsForUpdateAsync(orderId, ct)
                    ?? throw new KeyNotFoundException($"Order with id '{orderId}' not found.");

        EnsureEditable(order);

        var item = order.OrderGames.FirstOrDefault(x => x.ProductId == game.Id);

        if (item is null)
        {
            item = new OrderGame
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = game.Id,
                Price = game.Price,
                Quantity = 1,
                Discount = game.Discount,
            };

            await _validator.ValidateEnoughStockAsync(game, item.Quantity, ct);

            await _uow.Orders.AddDetailAsync(item, ct);
        }
        else
        {
            var newQuantity = item.Quantity + 1;
            await _validator.ValidateEnoughStockAsync(game, newQuantity, ct);
            item.Quantity = newQuantity;
        }

        await _uow.SaveChangesAsync(ct);
    }

    public async Task UpdateOrderDetailQuantityAsync(Guid detailId, int count, CancellationToken ct = default)
    {
        _validator.ValidateQuantityIsPositive(count);

        var detail = await _uow.Orders.GetDetailWithOrderAndProductForUpdateAsync(detailId, ct)
                     ?? throw new KeyNotFoundException($"Order detail with id '{detailId}' not found.");

        var order = detail.Order;

        EnsureEditable(order);

        await _validator.ValidateEnoughStockAsync(detail.Product, count, ct);

        detail.Quantity = count;

        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteOrderDetailAsync(Guid detailId, CancellationToken ct = default)
    {
        var detail = await _uow.Orders.GetDetailWithOrderAndProductForUpdateAsync(detailId, ct)
                     ?? throw new KeyNotFoundException($"Order detail with id '{detailId}' not found.");

        var order = detail.Order;

        EnsureEditable(order);

        order.OrderGames.Remove(detail);

        if (order.OrderGames.Count == 0)
        {
            await _uow.Orders.RemoveAsync(order, ct);
        }

        await _uow.SaveChangesAsync(ct);
    }

    public async Task ShipOrderAsync(Guid orderId, CancellationToken ct = default)
    {
        var order = await _uow.Orders.GetByIdWithDetailsForUpdateAsync(orderId, ct)
                    ?? throw new KeyNotFoundException($"Order with id '{orderId}' not found.");

        EnsureNotHistory(order);

        if (order.Status != OrderStatus.Paid)
        {
            throw new InvalidOperationException("Only paid orders can be shipped.");
        }

        order.Status = OrderStatus.Shipped;

        await _uow.SaveChangesAsync(ct);
        await NotifyOrderStatusChangedSafeAsync(order, ct);
    }

    private Guid GetCustomerIdOrThrow()
    {
        var id = _currentUser.UserId;
        if (id is null || id.Value == Guid.Empty)
        {
            throw new InvalidOperationException("User is not authenticated.");
        }

        return id.Value;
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

    private static DateTime GetHistoryCutoffUtc() => DateTime.UtcNow.Subtract(HistoryWindow);

    private static bool IsHistory(Order order)
    {
        var cutoff = GetHistoryCutoffUtc();
        return order.Date != null && order.Date.Value <= cutoff;
    }

    private static void EnsureNotHistory(Order order)
    {
        if (IsHistory(order))
        {
            throw new InvalidOperationException("Cannot edit order history.");
        }
    }

    private static void EnsureEditable(Order order)
    {
        EnsureNotHistory(order);

        if (order.Status is OrderStatus.Paid or OrderStatus.Cancelled or OrderStatus.Shipped)
        {
            throw new InvalidOperationException("Order cannot be edited in the current status.");
        }
    }
}
