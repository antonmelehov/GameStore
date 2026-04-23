using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Roles.Dto;
using Gamestore.Application.Features.Users.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Roles;

public sealed class RoleManagementService(IUnitOfWork uow, IRoleManagementServiceValidator validator)
    : IRoleManagementService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IRoleManagementServiceValidator _validator = validator;

    public async Task<List<RoleResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _uow.Roles.GetAllAsync(ct);
        return [.. list.Select(r => new RoleResponse { Id = r.Id, Name = r.Name })];
    }

    public async Task<RoleResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var role = await _validator.GetRoleOrThrowAsync(id, ct);
        return new RoleResponse { Id = role.Id, Name = role.Name };
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await _validator.EnsureRoleCanBeDeletedAsync(id, ct);

        var role = await _validator.GetRoleOrThrowAsync(id, ct);

        await _uow.Roles.DeleteAsync(role, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public Task<List<string>> GetAccessRightsAsync(CancellationToken ct = default)
        => _uow.AccessRights.GetAllNamesAsync(ct);

    public async Task<List<string>> GetRoleAccessRightsAsync(Guid roleId, CancellationToken ct = default)
    {
        _ = await _validator.GetRoleOrThrowAsync(roleId, ct);
        return await _uow.RoleAccessRights.GetPermissionNamesByRoleIdAsync(roleId, ct);
    }

    public async Task<RoleResponse> CreateAsync(CreateRoleRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateCreateRequestAsync(request, ct);

        var name = request.Role!.Name.Trim();

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = name,
        };

        await _uow.Roles.AddAsync(role, ct);

        var accessRightIds = await _validator.GetAccessRightIdsOrThrowAsync(request.AccessRights ?? [], ct);
        await _uow.RoleAccessRights.ReplacePermissionsAsync(role.Id, accessRightIds, ct);

        await _uow.SaveChangesAsync(ct);

        return new RoleResponse { Id = role.Id, Name = role.Name };
    }

    public async Task<RoleResponse> UpdateAsync(UpdateRoleRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateUpdateRequestAsync(request, ct);

        var role = await _validator.GetRoleOrThrowAsync(request.Role!.Id, ct);

        role.Name = request.Role.Name.Trim();

        var accessRightIds = await _validator.GetAccessRightIdsOrThrowAsync(request.AccessRights ?? [], ct);
        await _uow.RoleAccessRights.ReplacePermissionsAsync(role.Id, accessRightIds, ct);

        await _uow.SaveChangesAsync(ct);

        return new RoleResponse { Id = role.Id, Name = role.Name };
    }
}
