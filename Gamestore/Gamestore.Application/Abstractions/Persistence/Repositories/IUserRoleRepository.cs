using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IUserRoleRepository
{
    Task<List<Role>> GetRolesByUserIdAsync(Guid userId, CancellationToken ct = default);

    Task AddAsync(UserRole userRole, CancellationToken ct = default);

    Task ReplaceRolesAsync(Guid userId, IReadOnlyCollection<Guid> roleIds, CancellationToken ct = default);

    Task<bool> AnyUserHasRoleAsync(Guid roleId, CancellationToken ct = default);

    Task<bool> AnyUserInRoleAsync(string roleName, CancellationToken ct = default);

    Task<List<Guid>> GetActiveUserIdsByRoleNameAsync(string roleName, CancellationToken ct = default);
}