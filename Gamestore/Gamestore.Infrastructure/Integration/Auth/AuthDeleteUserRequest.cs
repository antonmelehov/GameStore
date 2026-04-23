namespace Gamestore.Infrastructure.Integration.Auth;

public sealed class AuthDeleteUserRequest
{
    public string Email { get; init; } = string.Empty;
}