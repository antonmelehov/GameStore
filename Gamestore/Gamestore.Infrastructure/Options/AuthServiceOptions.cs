namespace Gamestore.Infrastructure.Options;

public sealed class AuthServiceOptions
{
    public const string SectionName = "AuthService";

    public string BaseUrl { get; init; } = string.Empty;
}