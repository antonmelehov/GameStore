using System.Data;
using Bogus;
using Gamestore.Application.Common.Slug;

namespace Gamestore.Infrastructure.BigData;

public sealed class GameSeedBatchGenerator
{
    public static SeedBatch Generate(
        Faker faker,
        Guid[] publisherIds,
        Guid[] genreIds,
        Guid[] platformIds,
        int take,
        int globalStartIndex,
        string runId)
    {
        var games = CreateGamesTable();
        var gameGenres = CreateGameGenresTable();
        var gamePlatforms = CreateGamePlatformsTable();

        for (var i = 0; i < take; i++)
        {
            var globalIndex = globalStartIndex + i;

            var gameId = Guid.NewGuid();

            var name = TrimTo(faker.Commerce.ProductName(), 100);
            var description = TrimTo(faker.Lorem.Paragraphs(2), 1000);

            var price = faker.Random.Decimal(1m, 200m);
            var stock = faker.Random.Int(0, 2000);
            var discount = faker.Random.Int(0, 100);

            var publisherId = publisherIds[faker.Random.Int(0, publisherIds.Length - 1)];

            var key = BuildUniqueKey(name, runId, globalIndex);

            games.Rows.Add(
                gameId,
                name,
                key,
                description,
                price,
                stock,
                discount,
                publisherId,
                DateTime.UtcNow,
                0,           // ViewCount
                0L,          // ActiveCommentsCount
                false,       // IsDeleted
                DBNull.Value, // DeletedAt
                DBNull.Value, // ImageBlobName
                DBNull.Value); // ImageContentType

            foreach (var gid in PickDistinct(genreIds, faker, faker.Random.Int(1, 3)))
            {
                gameGenres.Rows.Add(gameId, gid);
            }

            foreach (var pid in PickDistinct(platformIds, faker, faker.Random.Int(1, 2)))
            {
                gamePlatforms.Rows.Add(gameId, pid);
            }
        }

        return new SeedBatch(games, gameGenres, gamePlatforms, take);
    }

    private static string BuildUniqueKey(string name, string runId, int globalIndex)
    {
        var suffix = $"-{runId}-{globalIndex:D6}";
        var maxSlugLen = Math.Max(3, 80 - suffix.Length);

        var slug = SlugGenerator.From(name, maxLen: maxSlugLen);
        if (string.IsNullOrWhiteSpace(slug))
        {
            slug = "game";
        }

        return slug + suffix;
    }

    private static IEnumerable<Guid> PickDistinct(Guid[] source, Faker faker, int count)
    {
        count = Math.Clamp(count, 1, Math.Min(3, source.Length));

        var picked = new HashSet<int>();

        while (picked.Count < count)
        {
            picked.Add(faker.Random.Int(0, source.Length - 1));
        }

        foreach (var idx in picked)
        {
            yield return source[idx];
        }
    }

    private static string TrimTo(string text, int maxLen)
        => text.Length <= maxLen ? text : text[..maxLen];

    private static DataTable CreateGamesTable()
    {
        var t = new DataTable();
        t.Columns.Add("Id", typeof(Guid));
        t.Columns.Add("Name", typeof(string));
        t.Columns.Add("Key", typeof(string));
        t.Columns.Add("Description", typeof(string));
        t.Columns.Add("Price", typeof(decimal));
        t.Columns.Add("UnitInStock", typeof(int));
        t.Columns.Add("Discount", typeof(int));
        t.Columns.Add("PublisherId", typeof(Guid));
        t.Columns.Add("CreatedAt", typeof(DateTime));
        t.Columns.Add("ViewCount", typeof(int));
        t.Columns.Add("ActiveCommentsCount", typeof(long));
        t.Columns.Add("IsDeleted", typeof(bool));
        t.Columns.Add("DeletedAt", typeof(DateTime));
        t.Columns.Add("ImageBlobName", typeof(string));
        t.Columns.Add("ImageContentType", typeof(string));
        return t;
    }

    private static DataTable CreateGameGenresTable()
    {
        var t = new DataTable();
        t.Columns.Add("GameId", typeof(Guid));
        t.Columns.Add("GenreId", typeof(Guid));
        return t;
    }

    private static DataTable CreateGamePlatformsTable()
    {
        var t = new DataTable();
        t.Columns.Add("GameId", typeof(Guid));
        t.Columns.Add("PlatformId", typeof(Guid));
        return t;
    }
}