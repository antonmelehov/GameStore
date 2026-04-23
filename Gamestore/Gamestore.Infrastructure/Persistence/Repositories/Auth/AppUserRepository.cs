using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories.Auth;

public sealed class AppUserRepository(AppDbContext db) : IAppUserRepository
{
    public async Task<List<AppUser>> GetAllActiveAsync(CancellationToken ct = default)
    {
        return await db.AppUsers
            .Where(u => !u.IsDeleted)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public Task<AppUser?> GetActiveByIdAsync(Guid id, CancellationToken ct = default)
    {
        return db.AppUsers.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, ct);
    }

    public async Task<List<AppUser>> GetActiveByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default)
    {
        var distinctIds = ids
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();

        if (distinctIds.Length == 0)
        {
            return [];
        }

        return await db.AppUsers
            .Where(u => !u.IsDeleted && distinctIds.Contains(u.Id))
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct = default)
    {
        return db.AppUsers.FirstOrDefaultAsync(u => u.Email == email, ct);
    }

    public Task AddAsync(AppUser user, CancellationToken ct = default)
        => db.AppUsers.AddAsync(user, ct).AsTask();
}