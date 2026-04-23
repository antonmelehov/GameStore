using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories.Auth;

public sealed class UserRoleRepository(AppDbContext db) : IUserRoleRepository
{
    public async Task<List<Role>> GetRolesByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await db.UserRoles
            .Where(ur => ur.AppUserId == userId)
            .Join(
                db.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (_, r) => r)
            .AsNoTracking()
            .Distinct()
            .ToListAsync(ct);
    }

    public Task AddAsync(UserRole userRole, CancellationToken ct = default)
        => db.UserRoles.AddAsync(userRole, ct).AsTask();

    public async Task ReplaceRolesAsync(Guid userId, IReadOnlyCollection<Guid> roleIds, CancellationToken ct = default)
    {
        var distinctRoleIds = roleIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToArray();

        var existing = await db.UserRoles
            .Where(ur => ur.AppUserId == userId)
            .ToListAsync(ct);

        db.UserRoles.RemoveRange(existing);

        if (distinctRoleIds.Length == 0)
        {
            return;
        }

        var newLinks = distinctRoleIds.Select(rid => new UserRole
        {
            AppUserId = userId,
            RoleId = rid,
        });

        await db.UserRoles.AddRangeAsync(newLinks, ct);
    }

    public Task<bool> AnyUserHasRoleAsync(Guid roleId, CancellationToken ct = default)
    {
        return db.UserRoles.AnyAsync(x => x.RoleId == roleId, ct);
    }

    public async Task<bool> AnyUserInRoleAsync(string roleName, CancellationToken ct = default)
    {
        return await db.UserRoles
            .Join(
                db.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new { ur, r })
            .Join(
                db.AppUsers,
                x => x.ur.AppUserId,
                u => u.Id,
                (x, u) => new { x.r, u })
            .AnyAsync(x => x.r.Name == roleName && !x.u.IsDeleted, ct);
    }

    public async Task<List<Guid>> GetActiveUserIdsByRoleNameAsync(string roleName, CancellationToken ct = default)
    {
        return await db.UserRoles
            .Join(
                db.Roles,
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => new { ur, r })
            .Join(
                db.AppUsers,
                x => x.ur.AppUserId,
                u => u.Id,
                (x, u) => new { x.ur, x.r, u })
            .Where(x => x.r.Name == roleName && !x.u.IsDeleted)
            .Select(x => x.ur.AppUserId)
            .Distinct()
            .ToListAsync(ct);
    }
}