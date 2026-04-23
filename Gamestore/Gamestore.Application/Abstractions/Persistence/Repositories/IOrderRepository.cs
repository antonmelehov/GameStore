using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct = default);

    Task RemoveAsync(Order order, CancellationToken ct = default);

    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<Order?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);

    Task<Order?> GetOpenCartByCustomerAsync(Guid customerId, CancellationToken ct = default);

    Task<Order?> GetOpenCartWithDetailsByCustomerAsync(Guid customerId, CancellationToken ct = default);

    Task<IReadOnlyList<Order>> GetPaidAndCancelledByCustomerAsync(Guid customerId, CancellationToken ct = default);

    Task<IReadOnlyList<Order>> GetPaidAndCancelledHistoryAsync(DateTime historyOlderThanUtc, CancellationToken ct = default);

    Task<Order?> GetByIdWithDetailsForUpdateAsync(Guid id, CancellationToken ct = default);

    Task<OrderGame?> GetDetailWithOrderAndProductForUpdateAsync(Guid detailId, CancellationToken ct = default);

    Task AddDetailAsync(OrderGame detail, CancellationToken ct = default);
}