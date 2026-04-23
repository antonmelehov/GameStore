using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Orders.Validation;

public sealed class OrderServiceValidator(IUnitOfWork unitOfWork) : ServicesValidator(unitOfWork), IOrderServiceValidator
{
    private const string GameNotExistErrorMessage = "Game with provided key does not exist.";

    private const string NotEnoughStockErrorMessage = "Requested quantity exceeds available stock.";

    private const string CartEmptyErrorMessage = "Cart is empty.";

    private const string GameKeyRequiredMessage = "Game key must be provided.";

    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task<Game> GetGameByKeyOrThrowAsync(string key, CancellationToken ct = default)
    {
        var game = await _uow.Games.GetByKeyAsync(key, ct);

        return game ?? throw new KeyNotFoundException($"{GameNotExistErrorMessage} Key: {key}");
    }

    public Task ValidateEnoughStockAsync(Game game, int desiredQuantity, CancellationToken ct = default)
    {
        if (desiredQuantity > game.UnitInStock)
        {
            throw new InvalidOperationException(NotEnoughStockErrorMessage);
        }

        return Task.CompletedTask;
    }

    public async Task<Order> GetOpenCartWithDetailsOrThrowAsync(Guid customerId, CancellationToken ct = default)
    {
        var order = await _uow.Orders.GetOpenCartWithDetailsByCustomerAsync(customerId, ct);

        return order ?? throw new KeyNotFoundException(CartEmptyErrorMessage);
    }

    public async Task<Order> GetOrderWithDetailsOrThrowAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _uow.Orders.GetByIdWithDetailsAsync(id, ct);

        return order ?? throw new KeyNotFoundException($"Order with id '{id}' not found.");
    }

    public void ValidateOrderAccessible(Order order, Guid customerId)
    {
        if (order.CustomerId != customerId || (order.Status != OrderStatus.Paid && order.Status != OrderStatus.Cancelled))
        {
            throw new KeyNotFoundException($"Order with id '{order.Id}' not found.");
        }
    }

    public OrderGame GetOrderItemOrThrow(Order order, Game game, string gameKey)
    {
        var item = order.OrderGames.FirstOrDefault(x => x.ProductId == game.Id);

        return item ?? throw new KeyNotFoundException($"Game with key '{gameKey}' is not in the cart.");
    }

    public void ValidateGameKeyIsNotNullOrWhiteSpace(string gameKey)
    {
        if (string.IsNullOrWhiteSpace(gameKey))
        {
            throw new ArgumentException(GameKeyRequiredMessage, nameof(gameKey));
        }
    }

    public void ValidateQuantityIsPositive(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentException("Count must be greater than 0.", nameof(count));
        }
    }
}
