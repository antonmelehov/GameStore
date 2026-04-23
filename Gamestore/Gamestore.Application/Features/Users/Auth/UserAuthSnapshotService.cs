using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Integration;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Users.Auth;

public sealed class UserAuthSnapshotService(IUnitOfWork uow) : IUserAuthSnapshotService
{
    private readonly IUnitOfWork _uow = uow;

    public async Task<UserAuthSnapshot> GetOrCreateSnapshotAsync(
        AuthUserInfo authUser,
        CancellationToken ct = default)
    {
        var (email, displayName) = PrepareAuthUser(authUser);

        var hasChanges = false;
        var user = await _uow.AppUsers.FindByEmailAsync(email, ct);
        if (user is null)
        {
            user = await CreateLocalUserWithDefaultRoleAsync(email, displayName, ct);
        }
        else if (user.IsDeleted)
        {
            throw new InvalidOperationException("User is deleted.");
        }
        else
        {
            if (!string.IsNullOrEmpty(displayName) &&
                !string.Equals(user.DisplayName, displayName, StringComparison.Ordinal))
            {
                user.DisplayName = displayName;
                hasChanges = true;
            }
        }

        var roles = await _uow.UserRoles.GetRolesByUserIdAsync(user.Id, ct);
        var roleNames = roles.Select(r => r.Name).Distinct(StringComparer.Ordinal).ToArray();
        var permissions = await _uow.AccessRights.GetPermissionNamesByUserIdAsync(user.Id, ct);

        if (hasChanges)
        {
            await _uow.SaveChangesAsync(ct);
        }

        return new UserAuthSnapshot
        {
            UserId = user.Id,
            Email = user.Email,
            DisplayName = string.IsNullOrWhiteSpace(user.DisplayName) ? email : user.DisplayName,
            Roles = roleNames,
            Permissions = permissions,
        };
    }

    private async Task<AppUser> CreateLocalUserWithDefaultRoleAsync(
        string email,
        string displayName,
        CancellationToken ct)
    {
        var decidedDisplayName = string.IsNullOrWhiteSpace(displayName) ? email : displayName;

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = email,
            DisplayName = decidedDisplayName,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false,
        };

        await _uow.AppUsers.AddAsync(user, ct);

        var shouldBootstrapAdmin = !await _uow.UserRoles.AnyUserInRoleAsync(DefaultRoles.Administrator, ct);

        var roleNameToAssign = shouldBootstrapAdmin
            ? DefaultRoles.Administrator
            : DefaultRoles.User;

        var roleId = await _uow.Roles.FindIdByNameAsync(roleNameToAssign, ct)
                     ?? throw new InvalidOperationException($"Default role '{roleNameToAssign}' not found in DB.");

        await _uow.UserRoles.AddAsync(
            new UserRole
            {
                AppUserId = user.Id,
                RoleId = roleId,
            },
            ct);

        await _uow.SaveChangesAsync(ct);

        return user;
    }

    private static string BuildDisplayName(AuthUserInfo authUser)
    {
        var first = (authUser.FirstName ?? string.Empty).Trim();
        var last = (authUser.LastName ?? string.Empty).Trim();

        var combined = string.Join(" ", new[] { first, last }.Where(s => !string.IsNullOrEmpty(s)));

        return combined.Trim();
    }

    private static (string Email, string DisplayName) PrepareAuthUser(AuthUserInfo authUser)
    {
        ArgumentNullException.ThrowIfNull(authUser);

        var email = (authUser.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("Auth user email is required.", nameof(authUser));
        }

        var displayName = BuildDisplayName(authUser);

        return (email, displayName);
    }
}