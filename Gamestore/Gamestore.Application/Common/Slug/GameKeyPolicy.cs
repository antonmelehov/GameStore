namespace Gamestore.Application.Common.Slug;

public static class GameKeyPolicy
{
    public static string? DecideNewKey(string oldName, string oldKey, string newName, string? candidateKeyRaw)
    {
        var nameChanged = !string.Equals(oldName, newName, StringComparison.Ordinal);

        string? newKey = null;

        if (string.IsNullOrWhiteSpace(candidateKeyRaw))
        {
            if (nameChanged)
            {
                newKey = SlugGenerator.From(newName);
            }
        }
        else if (!SlugGenerator.IsValid(candidateKeyRaw))
        {
            if (nameChanged)
            {
                newKey = SlugGenerator.From(newName);
            }
        }
        else
        {
            if (string.Equals(candidateKeyRaw, oldKey, StringComparison.Ordinal))
            {
                if (nameChanged)
                {
                    newKey = SlugGenerator.From(newName);
                }
            }
            else
            {
                newKey = candidateKeyRaw;
            }
        }

        if (newKey is not null && string.Equals(oldKey, newKey, StringComparison.Ordinal))
        {
            return null;
        }

        return newKey;
    }
}