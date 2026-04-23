using System.Text.RegularExpressions;

namespace Gamestore.Application.Common.Slug;

public static partial class SlugGenerator
{
    public static string From(string name, int maxLen = 80)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        var s = name.Trim().ToLowerInvariant()
            .Replace(' ', '-');

        s = NonAlnumDashRegex().Replace(s, "-");
        s = MultiDashRegex().Replace(s, "-").Trim('-');

        if (s.Length > maxLen)
        {
            s = s[..maxLen].Trim('-');
        }

        return s;
    }

    public static bool IsValid(string? slug, int minLen = 3, int maxLen = 80)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return false;
        }

        var s = slug.Trim();
        if (s.Length < minLen || s.Length > maxLen)
        {
            return false;
        }

        return ValidSlugRegex().IsMatch(s);
    }

    [GeneratedRegex("[^a-z0-9-]")]
    private static partial Regex NonAlnumDashRegex();

    [GeneratedRegex("[-]{2,}")]
    private static partial Regex MultiDashRegex();

    [GeneratedRegex("^[a-z0-9-]+$")]
    private static partial Regex ValidSlugRegex();
}