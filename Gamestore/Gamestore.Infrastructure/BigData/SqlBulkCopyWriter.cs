using System.Data;
using Microsoft.Data.SqlClient;

namespace Gamestore.Infrastructure.BigData;

public sealed class SqlBulkCopyWriter
{
    private const string GamesTable = "dbo.Games";
    private const string GameGenresTable = "dbo.GameGenres";
    private const string GamePlatformsTable = "dbo.GamePlatforms";

    private static readonly (string Source, string Destination)[] GamesMappings =
    [
        ("Id", "Id"),
        ("Name", "Name"),
        ("Key", "Key"),
        ("Description", "Description"),
        ("Price", "Price"),
        ("UnitInStock", "UnitInStock"),
        ("Discount", "Discount"),
        ("PublisherId", "PublisherId"),
        ("CreatedAt", "CreatedAt"),
        ("ViewCount", "ViewCount"),
        ("ActiveCommentsCount", "ActiveCommentsCount"),
        ("IsDeleted", "IsDeleted"),
        ("DeletedAt", "DeletedAt"),
        ("ImageBlobName", "ImageBlobName"),
        ("ImageContentType", "ImageContentType"),
    ];

    private static readonly (string Source, string Destination)[] GameGenresMappings =
    [
        ("GameId", "GameId"),
        ("GenreId", "GenreId"),
    ];

    private static readonly (string Source, string Destination)[] GamePlatformsMappings =
    [
        ("GameId", "GameId"),
        ("PlatformId", "PlatformId"),
    ];

    public static async Task WriteBatchAsync(string connectionString, SeedBatch batch, CancellationToken ct)
    {
        if (batch.GameCount == 0)
        {
            return;
        }

        await using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync(ct);

        await using var tx = await conn.BeginTransactionAsync(ct);

        await BulkCopyAsync(conn, (SqlTransaction)tx, GamesTable, batch.Games, GamesMappings, ct);
        await BulkCopyAsync(conn, (SqlTransaction)tx, GameGenresTable, batch.GameGenres, GameGenresMappings, ct);
        await BulkCopyAsync(conn, (SqlTransaction)tx, GamePlatformsTable, batch.GamePlatforms, GamePlatformsMappings, ct);

        await tx.CommitAsync(ct);
    }

    private static async Task BulkCopyAsync(
        SqlConnection conn,
        SqlTransaction tx,
        string table,
        DataTable data,
        IReadOnlyList<(string Source, string Destination)> mappings,
        CancellationToken ct)
    {
        if (data.Rows.Count == 0)
        {
            return;
        }

        using var bulk = new SqlBulkCopy(conn, SqlBulkCopyOptions.TableLock, tx)
        {
            DestinationTableName = table,
            BatchSize = data.Rows.Count,
            BulkCopyTimeout = 0,
            EnableStreaming = true,
        };

        foreach (var (source, dest) in mappings)
        {
            bulk.ColumnMappings.Add(source, dest);
        }

        await bulk.WriteToServerAsync(data, ct);
    }
}