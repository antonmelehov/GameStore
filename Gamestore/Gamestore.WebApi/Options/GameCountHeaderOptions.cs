namespace Gamestore.WebApi.Options;

public sealed class GameCountHeaderOptions
{
    public string HeaderName { get; set; } = "x-total-number-of-games";

    public bool Enabled { get; set; } = true;

    public Func<string, bool> PathFilter { get; set; } =
        path => path.StartsWith("/api", StringComparison.OrdinalIgnoreCase);
}