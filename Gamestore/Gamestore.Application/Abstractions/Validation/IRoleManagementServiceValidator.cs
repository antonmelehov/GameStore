using Gamestore.Application.Features.Roles.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Validation;

public interface IRoleManagementServiceValidator : IServicesValidator
{
    Task ValidateCreateRequestAsync(CreateRoleRequest request, CancellationToken ct = default);

    Task ValidateUpdateRequestAsync(UpdateRoleRequest request, CancellationToken ct = default);

    Task<Role> GetRoleOrThrowAsync(Guid id, CancellationToken ct = default);

    Task EnsureRoleCanBeDeletedAsync(Guid id, CancellationToken ct = default);

    Task<List<Guid>> GetAccessRightIdsOrThrowAsync(List<string> accessRights, CancellationToken ct = default);
}