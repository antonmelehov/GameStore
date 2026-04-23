using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Integration;
using Gamestore.Application.Abstractions.Security;
using Gamestore.Application.Abstractions.Services;

namespace Gamestore.Application.Features.Users;

public sealed class UserAuthService(
    IAuthServiceClient authClient,
    IUserAuthSnapshotService snapshotService,
    IJwtTokenGenerator jwt) : IUserAuthService
{
    private readonly IAuthServiceClient _authClient = authClient;
    private readonly IUserAuthSnapshotService _snapshotService = snapshotService;
    private readonly IJwtTokenGenerator _jwt = jwt;

    public async Task<string> LoginAsync(string login, string password, bool internalAuth, CancellationToken ct = default)
    {
        ValidateLoginParameters(login, password, internalAuth);

        var user = await _authClient.AuthenticateAsync(login.Trim(), password, ct);

        var snap = await _snapshotService.GetOrCreateSnapshotAsync(user, ct);

        return _jwt.CreateToken(
            snap.UserId,
            snap.Email,
            snap.DisplayName,
            snap.Roles,
            snap.Permissions);
    }

    private static void ValidateLoginParameters(string login, string password, bool internalAuth)
    {
        if (!internalAuth)
        {
            throw new ArgumentException("Only internalAuth=true is supported right now.", nameof(internalAuth));
        }

        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Login is required.", nameof(login));
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password is required.", nameof(password));
        }
    }
}