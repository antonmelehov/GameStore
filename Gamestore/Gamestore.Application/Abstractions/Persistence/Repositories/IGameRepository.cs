using Gamestore.Application.Common.Collections;
using Gamestore.Application.Features.Games.Filtering;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IGameRepository
{
    Task AddAsync(Game game, CancellationToken ct = default);

    Task UpdateAsync(Game game, CancellationToken ct = default);

    Task DeleteByKeyAsync(string key, CancellationToken ct = default);

    Task<Game?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<Game?> GetByKeyAsync(string key, CancellationToken ct = default);

    Task<bool> ExistsByKeyAsync(string key, CancellationToken ct = default);

    Task<bool> ExistsByKeyOtherAsync(Guid id, string key, CancellationToken ct = default);

    Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<Game>> GetByPlatformIdAsync(Guid platformId, CancellationToken ct = default);

    Task<IReadOnlyList<Game>> GetByGenreIdAsync(Guid genreId, CancellationToken ct = default);

    Task<Game?> GetAggregateForUpdateAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Game>> GetByPublisherIdAsync(Guid publisherId, CancellationToken ct = default);

    Task<int> CountAsync(CancellationToken ct = default);

    Task<PagedResult<Game>> GetByPipelineAsync(IEnumerable<IGameQueryStep<Game>> steps, CancellationToken ct = default);

    Task IncrementActiveCommentsCountAsync(Guid gameId, long delta, CancellationToken ct = default);

    Task<bool> TryDecreaseStockAsync(Guid gameId, int qty, CancellationToken ct = default);

    Task<Game?> GetAggregateForUpdateIncludingDeletedAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Game>> GetAllIncludingDeletedAsync(CancellationToken ct = default);
}