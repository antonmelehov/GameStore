using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Application.Common.Collections;
using Gamestore.Application.Features.Games.Filtering;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories;

public sealed class GameRepository(AppDbContext db) : IGameRepository
{
    public Task AddAsync(Game game, CancellationToken ct = default) =>
        db.Games.AddAsync(game, ct).AsTask();

    public Task UpdateAsync(Game game, CancellationToken ct = default)
    {
        db.Games.Update(game);
        return Task.CompletedTask;
    }

    public async Task DeleteByKeyAsync(string key, CancellationToken ct = default)
    {
        var entity = await db.Games.FirstOrDefaultAsync(x => x.Key == key, ct);
        if (entity is null || entity.IsDeleted)
        {
            return;
        }

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
    }

    public Task<Game?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .FirstOrDefaultAsync(g => g.Id == id && !g.IsDeleted, ct);

    public Task<Game?> GetByKeyAsync(string key, CancellationToken ct = default) =>
        db.Games
          .AsNoTracking()
          .FirstOrDefaultAsync(g => g.Key == key && !g.IsDeleted, ct);

    public Task<bool> ExistsByKeyAsync(string key, CancellationToken ct = default) =>
        db.Games.AnyAsync(g => g.Key == key && !g.IsDeleted, ct);

    public Task<bool> ExistsByKeyOtherAsync(Guid id, string key, CancellationToken ct = default) =>
        db.Games.AnyAsync(g => g.Key == key && g.Id != id && !g.IsDeleted, ct);

    public async Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken ct = default) =>
        await db.Games
                .Where(g => !g.IsDeleted)
                .AsNoTracking()
                .ToListAsync(ct);

    public async Task<IReadOnlyList<Game>> GetByPlatformIdAsync(Guid platformId, CancellationToken ct = default) =>
        await db.Games
                .AsNoTracking()
                .Where(g => !g.IsDeleted && g.GamePlatforms.Any(gp => gp.PlatformId == platformId))
                .ToListAsync(ct);

    public async Task<IReadOnlyList<Game>> GetByGenreIdAsync(Guid genreId, CancellationToken ct = default) =>
        await db.Games
                .AsNoTracking()
                .Where(g => !g.IsDeleted && g.GameGenres.Any(gg => gg.GenreId == genreId))
                .ToListAsync(ct);

    public Task<Game?> GetAggregateForUpdateAsync(Guid id, CancellationToken ct = default) =>
        db.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .FirstOrDefaultAsync(g => g.Id == id && !g.IsDeleted, ct);

    public async Task<IReadOnlyList<Game>> GetByPublisherIdAsync(Guid publisherId, CancellationToken ct = default) =>
        await db.Games
            .AsNoTracking()
            .Where(g => !g.IsDeleted && g.PublisherId == publisherId)
            .ToListAsync(ct);

    public Task<int> CountAsync(CancellationToken ct = default)
        => db.Games.CountAsync(g => !g.IsDeleted, ct);

    public async Task<PagedResult<Game>> GetByPipelineAsync(IEnumerable<IGameQueryStep<Game>> steps, CancellationToken ct = default)
    {
        var baseQuery = db.Games.AsNoTracking().Where(g => !g.IsDeleted);

        var filteredQuery = steps.OfType<IFilterQueryStep<Game>>().Aggregate(baseQuery, (current, step) => step.Apply(current));

        var totalCount = await filteredQuery.CountAsync(ct);

        var sortingSteps = steps.OfType<ISortingQueryStep<Game>>().ToList();

        var sortedQuery = sortingSteps[0].Apply(filteredQuery);

        var paginationSteps = steps.OfType<IPaginationQueryStep<Game>>().ToList();

        var pagedQuery = paginationSteps[0].Apply(sortedQuery);

        var items = await pagedQuery.ToListAsync(ct);

        return new PagedResult<Game>
        {
            Items = items,
            TotalCount = totalCount,
        };
    }

    public async Task IncrementActiveCommentsCountAsync(Guid gameId, long delta, CancellationToken ct = default)
    {
        await db.Games
            .Where(g => g.Id == gameId)
            .ExecuteUpdateAsync(
                s => s.SetProperty(
                    g => g.ActiveCommentsCount,
                    g => g.ActiveCommentsCount + delta),
                ct);
    }

    public async Task<bool> TryDecreaseStockAsync(Guid gameId, int qty, CancellationToken ct = default)
    {
        var affected = await db.Games
            .Where(g => g.Id == gameId && g.UnitInStock >= qty)
            .ExecuteUpdateAsync(
                s => s.SetProperty(g => g.UnitInStock, g => g.UnitInStock - qty),
                ct);

        return affected == 1;
    }

    public Task<Game?> GetAggregateForUpdateIncludingDeletedAsync(Guid id, CancellationToken ct = default) =>
        db.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task<IReadOnlyList<Game>> GetAllIncludingDeletedAsync(CancellationToken ct = default) =>
        await db.Games
            .AsNoTracking()
            .ToListAsync(ct);
}
