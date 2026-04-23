using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories.Auth;

public sealed class RoleRepository(AppDbContext db) : IRoleRepository
{
    public Task<List<Role>> GetAllAsync(CancellationToken ct = default)
    {
        return db.Roles
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return db.Roles.FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<Guid?> FindIdByNameAsync(string name, CancellationToken ct = default)
    {
        return await db.Roles
            .Where(r => r.Name == name)
            .Select(r => (Guid?)r.Id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<List<Role>> GetByIdsAsync(List<Guid> ids, CancellationToken ct = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await db.Roles
            .Where(r => ids.Contains(r.Id))
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
    {
        return db.Roles.AnyAsync(r => r.Name == name, ct);
    }

    public Task<bool> ExistsByNameOtherAsync(Guid id, string name, CancellationToken ct = default)
    {
        return db.Roles.AnyAsync(r => r.Id != id && r.Name == name, ct);
    }

    public Task<bool> HasUsersAsync(Guid roleId, CancellationToken ct = default)
    {
        return db.UserRoles.AnyAsync(ur => ur.RoleId == roleId, ct);
    }

    public Task AddAsync(Role role, CancellationToken ct = default)
        => db.Roles.AddAsync(role, ct).AsTask();

    public Task UpdateAsync(Role role, CancellationToken ct = default)
    {
        db.Roles.Update(role);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Role role, CancellationToken ct = default)
    {
        db.Roles.Remove(role);
        return Task.CompletedTask;
    }
}