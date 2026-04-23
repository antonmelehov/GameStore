using Gamestore.Application.Features.Orders.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IOrderService
{
    Task AddGameToCartAsync(string gameKey, CancellationToken ct = default);

    Task RemoveGameFromCartAsync(string gameKey, CancellationToken ct = default);

    Task<IReadOnlyList<OrderItemResponse>> GetCartAsync(CancellationToken ct = default);

    Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(CancellationToken ct = default);

    Task<OrderResponse> GetOrderAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<OrderItemResponse>> GetOrderDetailsAsync(Guid id, CancellationToken ct = default);

    Task UpdateOrderDetailQuantityAsync(Guid detailId, int count, CancellationToken ct = default);

    Task DeleteOrderDetailAsync(Guid detailId, CancellationToken ct = default);

    Task ShipOrderAsync(Guid orderId, CancellationToken ct = default);

    Task AddOrderDetailAsync(Guid orderId, string gameKey, CancellationToken ct = default);
}