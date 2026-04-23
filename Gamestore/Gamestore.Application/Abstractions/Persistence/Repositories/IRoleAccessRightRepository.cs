namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IRoleAccessRightRepository
{
    Task<List<string>> GetPermissionNamesByRoleIdAsync(Guid roleId, CancellationToken ct = default);

    Task ReplacePermissionsAsync(Guid roleId, List<Guid> accessRightIds, CancellationToken ct = default);
}