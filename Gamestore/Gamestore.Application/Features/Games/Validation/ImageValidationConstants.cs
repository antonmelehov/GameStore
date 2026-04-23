namespace Gamestore.Application.Features.Games.Validation;

public static class ImageValidationConstants
{
    public const int MaxImageBytes = 5 * 1024 * 1024;

    public const int MaxBase64Chars = 7_000_000;

    public const string Base64CharsPattern = "^[A-Za-z0-9+/=\\r\\n]+$";

    public static readonly IReadOnlySet<string> AllowedMimeTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "image/png",
        "image/jpeg",
        "image/jpg",
    };
}