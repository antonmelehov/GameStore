using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories;

public sealed class GenreRepository(AppDbContext db) : IGenreRepository
{
    public Task AddAsync(Genre genre, CancellationToken ct = default) =>
        db.Genres.AddAsync(genre, ct).AsTask();

    public Task UpdateAsync(Genre genre, CancellationToken ct = default)
    {
        db.Genres.Update(genre);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        db.Genres.Remove(new Genre { Id = id });
        return Task.CompletedTask;
    }

    public Task<Genre?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Genres.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken ct = default) =>
        await db.Genres.AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Genre>> GetChildrenAsync(Guid parentId, CancellationToken ct = default) =>
        await db.Genres.AsNoTracking()
            .Where(g => g.ParentGenreId == parentId)
            .OrderBy(g => g.Name)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Genre>> GetByGameKeyAsync(string key, CancellationToken ct = default) =>
        await db.Genres.AsNoTracking()
            .Where(g => g.GameGenres.Any(gg => gg.Game.Key == key))
            .OrderBy(x => x.Name)
            .ToListAsync(ct);

    public Task<bool> HasChildrenAsync(Guid id, CancellationToken ct = default)
        => db.Genres.AnyAsync(g => g.ParentGenreId == id, ct);

    public Task<bool> HasGamesAsync(Guid id, CancellationToken ct = default)
        => db.GameGenres.AnyAsync(gg => gg.GenreId == id, ct);

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
        => db.Genres.AnyAsync(g => g.Name == name, ct);

    public Task<bool> ExistsByNameOtherAsync(Guid id, string name, CancellationToken ct = default)
        => db.Genres.AnyAsync(g => g.Id != id && g.Name == name, ct);

    public async Task<bool> AllExistAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0)
        {
            return true;
        }

        var count = await db.Genres
            .Where(g => list.Contains(g.Id))
            .CountAsync(ct);

        return count == list.Count;
    }
}