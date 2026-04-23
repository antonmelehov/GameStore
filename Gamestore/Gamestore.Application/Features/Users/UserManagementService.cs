using Gamestore.Application.Abstractions.Integration;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Users.Dto;
using Gamestore.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Gamestore.Application.Features.Users;

public sealed class UserManagementService(
    IUnitOfWork uow,
    IUserManagementServiceValidator validator,
    IAuthServiceClient authClient,
    ILogger<UserManagementService> logger) : IUserManagementService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IUserManagementServiceValidator _validator = validator;
    private readonly IAuthServiceClient _authClient = authClient;
    private readonly ILogger<UserManagementService> _logger = logger;

    public async Task<List<UserResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await _uow.AppUsers.GetAllActiveAsync(ct);

        return [.. users.Select(u => new UserResponse { Id = u.Id, Name = u.DisplayName })];
    }

    public async Task<UserResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _validator.GetActiveUserOrThrowAsync(id, ct);

        return new UserResponse { Id = user.Id, Name = user.DisplayName };
    }

    public async Task<List<RoleResponse>> GetRolesAsync(Guid userId, CancellationToken ct = default)
    {
        _ = await _validator.GetActiveUserOrThrowAsync(userId, ct);

        var roles = await _uow.UserRoles.GetRolesByUserIdAsync(userId, ct);

        return [.. roles.Select(r => new RoleResponse { Id = r.Id, Name = r.Name })];
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateCreateRequestAsync(request, ct);

        var email = request.User.Email.Trim().ToLowerInvariant();
        var displayName = BuildDisplayName(request.User.FirstName, request.User.LastName, email);

        await _authClient.CreateUserAsync(
            email: email,
            firstName: request.User.FirstName.Trim(),
            lastName: request.User.LastName.Trim(),
            password: request.Password,
            ct: ct);

        try
        {
            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                Email = email,
                DisplayName = displayName,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false,
            };

            await _uow.AppUsers.AddAsync(user, ct);

            var roleIds = (request.Roles ?? []).Where(x => x != Guid.Empty).Distinct().ToList();
            await _uow.UserRoles.ReplaceRolesAsync(user.Id, roleIds, ct);

            await _uow.SaveChangesAsync(ct);

            return new UserResponse { Id = user.Id, Name = user.DisplayName };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create local user after AuthService user was created. Email={Email}. Attempting rollback in AuthService.",
                email);
            try
            {
                await _authClient.DeleteUserAsync(email, ct);
            }
            catch (Exception rollbackEx)
            {
                _logger.LogWarning(
                    rollbackEx,
                    "AuthService rollback failed (DeleteUser). Email={Email}. AuthService may contain orphan user.",
                    email);
            }

            throw;
        }
    }

    public async Task<UserResponse> UpdateAsync(UpdateUserRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateUpdateRequestAsync(request, ct);

        var user = await _validator.GetActiveUserOrThrowAsync(request.User.Id, ct);

        var email = user.Email;
        var displayName = BuildDisplayName(request.User.FirstName, request.User.LastName, email);

        await _authClient.UpdateUserAsync(
            originalEmail: email,
            email: email,
            firstName: request.User.FirstName.Trim(),
            lastName: request.User.LastName.Trim(),
            password: request.Password,
            ct: ct);

        user.DisplayName = displayName;

        var roleIds = (request.Roles ?? []).Where(x => x != Guid.Empty).Distinct().ToList();
        await _uow.UserRoles.ReplaceRolesAsync(user.Id, roleIds, ct);

        await _uow.SaveChangesAsync(ct);

        return new UserResponse { Id = user.Id, Name = user.DisplayName };
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _validator.GetActiveUserOrThrowAsync(id, ct);

        await _authClient.DeleteUserAsync(user.Email, ct);

        user.IsDeleted = true;
        await _uow.SaveChangesAsync(ct);
    }

    private static string BuildDisplayName(string firstName, string lastName, string email)
    {
        var first = (firstName ?? string.Empty).Trim();
        var last = (lastName ?? string.Empty).Trim();

        var combined = string.Join(" ", new[] { first, last }.Where(s => !string.IsNullOrWhiteSpace(s))).Trim();

        return string.IsNullOrWhiteSpace(combined) ? email : combined;
    }
}
