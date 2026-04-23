namespace Gamestore.Application.Abstractions.Integration;

public sealed class AuthUserInfo
{
    public string Email { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;
}