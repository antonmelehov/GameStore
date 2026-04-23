namespace Gamestore.Infrastructure.Integration.Auth;

public sealed class AuthRequest
{
    public string Email { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;
}