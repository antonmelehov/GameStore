namespace Gamestore.Infrastructure.Integration.Auth;

public sealed class AuthResponse
{
    public string Email { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;
}