using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Validation;

public interface IOrderServiceValidator : IServicesValidator
{
    Task<Game> GetGameByKeyOrThrowAsync(string key, CancellationToken ct = default);

    Task ValidateEnoughStockAsync(Game game, int desiredQuantity, CancellationToken ct = default);

    Task<Order> GetOpenCartWithDetailsOrThrowAsync(Guid customerId, CancellationToken ct = default);

    Task<Order> GetOrderWithDetailsOrThrowAsync(Guid id, CancellationToken ct = default);

    void ValidateOrderAccessible(Order order, Guid customerId);

    OrderGame GetOrderItemOrThrow(Order order, Game game, string gameKey);

    void ValidateGameKeyIsNotNullOrWhiteSpace(string gameKey);

    void ValidateQuantityIsPositive(int count);
}