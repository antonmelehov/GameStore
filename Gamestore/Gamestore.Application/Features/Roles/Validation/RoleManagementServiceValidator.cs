using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Roles.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Roles.Validation;

public sealed class RoleManagementServiceValidator(IUnitOfWork unitOfWork)
    : ServicesValidator(unitOfWork), IRoleManagementServiceValidator
{
    private const string RoleNotFound = "Role with provided id does not exist.";
    private const string RoleNameUnique = "Role name must be unique.";
    private const string DefaultRoleImmutable = "Default role cannot be modified or deleted.";
    private const string UnknownAccessRight = "One or more access rights do not exist.";
    private const string RoleInUse = "Cannot delete role because it is assigned to one or more users.";
    private const string RoleNameIsRequired = "Role name is required.";
    private const string RoleIdIsRequired = "Role id is required.";

    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task ValidateCreateRequestAsync(CreateRoleRequest request, CancellationToken ct = default)
    {
        var name = ValidateCreateRequestParameters(request);

        if (await _uow.Roles.ExistsByNameAsync(name, ct))
        {
            throw new InvalidOperationException(RoleNameUnique);
        }

        _ = await GetAccessRightIdsOrThrowAsync(request.AccessRights ?? [], ct);
    }

    public async Task ValidateUpdateRequestAsync(UpdateRoleRequest request, CancellationToken ct = default)
    {
        var (id, name) = ValidateUpdateRequestParameters(request);

        var existing = await GetRoleOrThrowAsync(id, ct);

        if (IsDefaultRole(existing.Name))
        {
            throw new InvalidOperationException(DefaultRoleImmutable);
        }

        if (await _uow.Roles.ExistsByNameOtherAsync(existing.Id, name, ct))
        {
            throw new InvalidOperationException(RoleNameUnique);
        }

        _ = await GetAccessRightIdsOrThrowAsync(request.AccessRights ?? [], ct);
    }

    public async Task<Role> GetRoleOrThrowAsync(Guid id, CancellationToken ct = default)
    {
        var role = await _uow.Roles.GetByIdAsync(id, ct);
        return role ?? throw new KeyNotFoundException($"{RoleNotFound} Id: {id}");
    }

    public async Task EnsureRoleCanBeDeletedAsync(Guid id, CancellationToken ct = default)
    {
        var role = await GetRoleOrThrowAsync(id, ct);

        if (IsDefaultRole(role.Name))
        {
            throw new InvalidOperationException(DefaultRoleImmutable);
        }

        var inUse = await _uow.UserRoles.AnyUserHasRoleAsync(id, ct);
        if (inUse)
        {
            throw new InvalidOperationException(RoleInUse);
        }
    }

    public async Task<List<Guid>> GetAccessRightIdsOrThrowAsync(List<string> accessRights, CancellationToken ct = default)
    {
        var normalized = (accessRights ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (normalized.Count == 0)
        {
            return [];
        }

        var ids = await _uow.AccessRights.GetIdsByNamesAsync(normalized, ct);

        if (ids.Count != normalized.Count)
        {
            throw new InvalidOperationException(UnknownAccessRight);
        }

        return ids;
    }

    private static bool IsDefaultRole(string roleName)
    {
        return string.Equals(roleName, DefaultRoles.Administrator, StringComparison.Ordinal) ||
               string.Equals(roleName, DefaultRoles.Manager, StringComparison.Ordinal) ||
               string.Equals(roleName, DefaultRoles.Moderator, StringComparison.Ordinal) ||
               string.Equals(roleName, DefaultRoles.User, StringComparison.Ordinal) ||
               string.Equals(roleName, DefaultRoles.Guest, StringComparison.Ordinal);
    }

    private static string ValidateCreateRequestParameters(CreateRoleRequest request)
    {
        var name = (request.Role?.Name ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(RoleNameIsRequired, nameof(request));
        }

        return name;
    }

    private static (Guid Id, string Name) ValidateUpdateRequestParameters(UpdateRoleRequest request)
    {
        if (request.Role is null || request.Role.Id == Guid.Empty)
        {
            throw new ArgumentException(RoleIdIsRequired, nameof(request));
        }

        var name = (request.Role.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(RoleNameIsRequired, nameof(request));
        }

        return (request.Role.Id, name);
    }
}
