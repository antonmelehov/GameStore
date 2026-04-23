using Gamestore.Application.Features.Roles.Dto;
using Gamestore.Application.Features.Users.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IRoleManagementService
{
    Task<List<RoleResponse>> GetAllAsync(CancellationToken ct = default);

    Task<RoleResponse> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<List<string>> GetAccessRightsAsync(CancellationToken ct = default);

    Task<List<string>> GetRoleAccessRightsAsync(Guid roleId, CancellationToken ct = default);

    Task<RoleResponse> CreateAsync(CreateRoleRequest request, CancellationToken ct = default);

    Task<RoleResponse> UpdateAsync(UpdateRoleRequest request, CancellationToken ct = default);
}