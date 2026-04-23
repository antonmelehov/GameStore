using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories.Auth;

public sealed class RoleAccessRightRepository(AppDbContext db) : IRoleAccessRightRepository
{
    public Task<List<string>> GetPermissionNamesByRoleIdAsync(Guid roleId, CancellationToken ct = default)
    {
        return db.RoleAccessRights
            .Where(x => x.RoleId == roleId)
            .Join(
                db.AccessRights,
                rar => rar.AccessRightId,
                ar => ar.Id,
                (_, ar) => ar.Name)
            .Distinct()
            .ToListAsync(ct);
    }

    public async Task ReplacePermissionsAsync(Guid roleId, List<Guid> accessRightIds, CancellationToken ct = default)
    {
        var distinct = accessRightIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        var existing = await db.RoleAccessRights
            .Where(x => x.RoleId == roleId)
            .ToListAsync(ct);

        db.RoleAccessRights.RemoveRange(existing);

        if (distinct.Count == 0)
        {
            return;
        }

        var links = distinct.Select(id => new RoleAccessRight
        {
            RoleId = roleId,
            AccessRightId = id,
        });

        await db.RoleAccessRights.AddRangeAsync(links, ct);
    }
}