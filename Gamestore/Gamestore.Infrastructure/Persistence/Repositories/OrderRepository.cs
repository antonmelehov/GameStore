using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository(AppDbContext db) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        await db.Orders.AddAsync(order, ct);
    }

    public Task RemoveAsync(Order order, CancellationToken ct = default)
    {
        db.Orders.Remove(order);
        return Task.CompletedTask;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Orders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public async Task<Order?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
    {
        return await db.Orders
            .Include(o => o.OrderGames)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public async Task<Order?> GetOpenCartByCustomerAsync(Guid customerId, CancellationToken ct = default)
    {
        return await db.Orders
            .FirstOrDefaultAsync(
                o => o.CustomerId == customerId && o.Status == OrderStatus.Open,
                ct);
    }

    public async Task<Order?> GetOpenCartWithDetailsByCustomerAsync(Guid customerId, CancellationToken ct = default)
    {
        return await db.Orders
            .Include(o => o.OrderGames)
            .FirstOrDefaultAsync(
                o => o.CustomerId == customerId && o.Status == OrderStatus.Open,
                ct);
    }

    public async Task<IReadOnlyList<Order>> GetPaidAndCancelledByCustomerAsync(Guid customerId, CancellationToken ct = default)
    {
        return await db.Orders
            .Where(o => o.CustomerId == customerId &&
                        (o.Status == OrderStatus.Paid || o.Status == OrderStatus.Cancelled))
            .OrderByDescending(o => o.Date)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Order>> GetPaidAndCancelledHistoryAsync(DateTime historyOlderThanUtc, CancellationToken ct = default)
    {
        return await db.Orders
            .Where(o =>
                (o.Status == OrderStatus.Paid || o.Status == OrderStatus.Cancelled) &&
                o.Date != null &&
                o.Date <= historyOlderThanUtc)
            .OrderByDescending(o => o.Date)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public Task<Order?> GetByIdWithDetailsForUpdateAsync(Guid id, CancellationToken ct = default)
    {
        return db.Orders
            .Include(o => o.OrderGames)
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public Task<OrderGame?> GetDetailWithOrderAndProductForUpdateAsync(Guid detailId, CancellationToken ct = default)
    {
        return db.OrderGames
            .Include(og => og.Order)
            .Include(og => og.Product)
            .FirstOrDefaultAsync(og => og.Id == detailId, ct);
    }

    public Task AddDetailAsync(OrderGame detail, CancellationToken ct = default)
        => db.OrderGames.AddAsync(detail, ct).AsTask();
}
