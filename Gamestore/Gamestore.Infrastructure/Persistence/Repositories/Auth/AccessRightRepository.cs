using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories.Auth;

public sealed class AccessRightRepository(AppDbContext db) : IAccessRightRepository
{
    public async Task<List<string>> GetPermissionNamesByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        var roleIdsQuery = db.UserRoles
            .Where(ur => ur.AppUserId == userId)
            .Select(ur => ur.RoleId);

        return await db.RoleAccessRights
            .Where(rar => roleIdsQuery.Contains(rar.RoleId))
            .Join(
                db.AccessRights,
                rar => rar.AccessRightId,
                ar => ar.Id,
                (_, ar) => ar.Name)
            .Distinct()
            .ToListAsync(ct);
    }

    public Task<List<string>> GetAllNamesAsync(CancellationToken ct = default)
    {
        return db.AccessRights
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<List<AccessRight>> GetByNamesAsync(List<string> names, CancellationToken ct = default)
    {
        if (names.Count == 0)
        {
            return [];
        }

        var distinct = names
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (distinct.Count == 0)
        {
            return [];
        }

        return await db.AccessRights
            .Where(ar => distinct.Contains(ar.Name))
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public Task<List<Guid>> GetIdsByNamesAsync(List<string> names, CancellationToken ct = default)
    {
        if (names.Count == 0)
        {
            return Task.FromResult(new List<Guid>());
        }

        return db.AccessRights
            .Where(x => names.Contains(x.Name))
            .Select(x => x.Id)
            .ToListAsync(ct);
    }

    public async Task<bool> HasAccessRightAsync(Guid userId, string accessRightName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(accessRightName))
        {
            return false;
        }

        var normalized = accessRightName.Trim();

        var roleIdsQuery = db.UserRoles
            .Where(ur => ur.AppUserId == userId)
            .Select(ur => ur.RoleId);

        return await db.RoleAccessRights
            .Where(rar => roleIdsQuery.Contains(rar.RoleId))
            .Join(
                db.AccessRights,
                rar => rar.AccessRightId,
                ar => ar.Id,
                (_, ar) => ar.Name)
            .AnyAsync(name => name == normalized, ct);
    }
}