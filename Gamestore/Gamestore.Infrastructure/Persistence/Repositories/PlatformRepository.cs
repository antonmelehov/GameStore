using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories;

public sealed class PlatformRepository(AppDbContext db) : IPlatformRepository
{
    public Task AddAsync(Platform platform, CancellationToken ct = default) =>
        db.Platforms.AddAsync(platform, ct).AsTask();

    public Task UpdateAsync(Platform platform, CancellationToken ct = default)
    {
        db.Platforms.Update(platform);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await db.Platforms.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is not null)
        {
            db.Platforms.Remove(entity);
        }
    }

    public Task<Platform?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Platforms.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Platform>> GetAllAsync(CancellationToken ct = default) =>
        await db.Platforms.AsNoTracking()
            .OrderBy(x => x.Type)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Platform>> GetByGameKeyAsync(string key, CancellationToken ct = default) =>
        await db.Platforms.AsNoTracking()
            .Where(p => p.GamePlatforms.Any(gp => gp.Game.Key == key))
            .OrderBy(x => x.Type)
            .ToListAsync(ct);

    public Task<bool> ExistsByTypeAsync(string type, CancellationToken ct)
        => db.Platforms.AnyAsync(p => p.Type == type, ct);

    public Task<bool> ExistsByTypeOtherAsync(Guid id, string type, CancellationToken ct)
        => db.Platforms.AnyAsync(p => p.Id != id && p.Type == type, ct);

    public Task<bool> HasGamesAsync(Guid id, CancellationToken ct)
        => db.GamePlatforms.AnyAsync(gp => gp.PlatformId == id, ct);

    public async Task<bool> AllExistAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0)
        {
            return true;
        }

        var count = await db.Platforms
            .Where(p => list.Contains(p.Id))
            .CountAsync(ct);

        return count == list.Count;
    }
}