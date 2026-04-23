using System.Data;

namespace Gamestore.Infrastructure.BigData;

public sealed class SeedBatch(
    DataTable games,
    DataTable gameGenres,
    DataTable gamePlatforms,
    int gameCount)
{
    public DataTable Games { get; } = games;

    public DataTable GameGenres { get; } = gameGenres;

    public DataTable GamePlatforms { get; } = gamePlatforms;

    public int GameCount { get; } = gameCount;
}