using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Users.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Users.Validation;

public sealed class UserManagementServiceValidator(IUnitOfWork unitOfWork)
    : ServicesValidator(unitOfWork), IUserManagementServiceValidator
{
    private const string UserNotFoundMessage = "User with provided id does not exist.";
    private const string EmailAlreadyExistsMessage = "User with this email already exists.";
    private const string RolesNotFoundMessage = "One or more roles do not exist.";

    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task<AppUser> GetActiveUserOrThrowAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _uow.AppUsers.GetActiveByIdAsync(id, ct);
        return user ?? throw new KeyNotFoundException($"{UserNotFoundMessage} Id: {id}");
    }

    public async Task ValidateCreateRequestAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var email = request.User.Email.Trim().ToLowerInvariant();

        var existing = await _uow.AppUsers.FindByEmailAsync(email, ct);
        if (existing is not null)
        {
            throw new InvalidOperationException(EmailAlreadyExistsMessage);
        }

        _ = await GetRolesByIdsOrThrowAsync(request.Roles, ct);
    }

    public async Task ValidateUpdateRequestAsync(UpdateUserRequest request, CancellationToken ct = default)
    {
        _ = await GetActiveUserOrThrowAsync(request.User.Id, ct);

        _ = await GetRolesByIdsOrThrowAsync(request.Roles, ct);
    }

    public async Task<List<Role>> GetRolesByIdsOrThrowAsync(List<Guid> roleIds, CancellationToken ct = default)
    {
        roleIds ??= [];

        var distinct = roleIds.Where(id => id != Guid.Empty).Distinct().ToList();

        if (distinct.Count == 0)
        {
            return [];
        }

        var roles = await _uow.Roles.GetByIdsAsync(distinct, ct);

        if (roles.Count != distinct.Count)
        {
            throw new KeyNotFoundException(RolesNotFoundMessage);
        }

        return roles;
    }
}
