namespace Gamestore.Infrastructure.Options;

public sealed class GameStatisticsOptions
{
    public bool EnableCaching { get; set; } = true;

    public TimeSpan CacheTtl { get; set; } = TimeSpan.FromMinutes(1);
}