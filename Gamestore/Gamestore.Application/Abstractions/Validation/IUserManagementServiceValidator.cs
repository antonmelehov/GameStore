using Gamestore.Application.Features.Users.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Validation;

public interface IUserManagementServiceValidator : IServicesValidator
{
    Task<AppUser> GetActiveUserOrThrowAsync(Guid id, CancellationToken ct = default);

    Task ValidateCreateRequestAsync(CreateUserRequest request, CancellationToken ct = default);

    Task ValidateUpdateRequestAsync(UpdateUserRequest request, CancellationToken ct = default);

    Task<List<Role>> GetRolesByIdsOrThrowAsync(List<Guid> roleIds, CancellationToken ct = default);
}