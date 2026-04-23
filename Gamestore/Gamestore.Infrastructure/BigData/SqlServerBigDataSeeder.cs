using System.Threading.Channels;
using Bogus;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Features.BigData;
using Gamestore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gamestore.Infrastructure.BigData;

public sealed class SqlServerBigDataSeeder(
    IUnitOfWork uow,
    AppDbContext db,
    ILogger<SqlServerBigDataSeeder> logger) : IBigDataSeeder
{
    private readonly IUnitOfWork _uow = uow;
    private readonly AppDbContext _db = db;
    private readonly ILogger<SqlServerBigDataSeeder> _logger = logger;

    public async Task SeedAsync(BigDataSeedOptions options, CancellationToken ct = default)
    {
        var count = options.Count <= 0 ? 100_000 : options.Count;
        var batchSize = options.BatchSize <= 0 ? 5_000 : options.BatchSize;
        var dop = options.DegreeOfParallelism <= 0 ? 4 : options.DegreeOfParallelism;

        batchSize = Math.Clamp(batchSize, 500, 20_000);
        dop = Math.Clamp(dop, 1, 16);

        _logger.LogInformation("BigData seeding started: Count={Count}, BatchSize={BatchSize}, DOP={DOP}", count, batchSize, dop);

        var publisherIds = (await _uow.Publishers.GetAllAsync(ct)).Select(x => x.Id).ToArray();
        var genreIds = (await _uow.Genres.GetAllAsync(ct)).Select(x => x.Id).ToArray();
        var platformIds = (await _uow.Platforms.GetAllAsync(ct)).Select(x => x.Id).ToArray();

        if (publisherIds.Length == 0 || genreIds.Length == 0 || platformIds.Length == 0)
        {
            throw new InvalidOperationException(
                "Cannot seed games: Publishers/Genres/Platforms are missing in DB. Populate them first.");
        }

        var connectionString = _db.Database.GetDbConnection().ConnectionString;
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Database connection string is not available.");
        }

        var totalBatches = (int)Math.Ceiling(count / (double)batchSize);

        var runId = Guid.NewGuid().ToString("N")[..6];

        var channel = Channel.CreateBounded<SeedBatch>(new BoundedChannelOptions(dop * 2)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.Wait,
        });

        var batchIndex = -1;

        var producers = Enumerable.Range(0, dop).Select(_ => Task.Run(
            async () =>
        {
            var faker = new Faker("en");

            while (true)
            {
                var idx = Interlocked.Increment(ref batchIndex);
                if (idx >= totalBatches)
                {
                    break;
                }

                var start = idx * batchSize;
                var take = Math.Min(batchSize, count - start);

                var batch = GameSeedBatchGenerator.Generate(
                    faker,
                    publisherIds,
                    genreIds,
                    platformIds,
                    take,
                    globalStartIndex: start,
                    runId: runId);

                await channel.Writer.WriteAsync(batch, ct);
            }
        },
            ct)).ToArray();

        var consumer = ConsumeAsync(channel.Reader, connectionString, count, ct);

        await Task.WhenAll(producers);
        channel.Writer.Complete();

        await consumer;

        _logger.LogInformation("BigData seeding completed.");
    }

    private async Task ConsumeAsync(ChannelReader<SeedBatch> reader, string connectionString, int totalCount, CancellationToken ct)
    {
        var inserted = 0;
        var startedAt = DateTime.UtcNow;

        await foreach (var batch in reader.ReadAllAsync(ct))
        {
            await SqlBulkCopyWriter.WriteBatchAsync(connectionString, batch, ct);
            inserted += batch.GameCount;

            if (inserted % 10_000 == 0 || inserted == totalCount)
            {
                var elapsed = DateTime.UtcNow - startedAt;
                _logger.LogInformation("Seeded {Inserted}/{Total} games in {Seconds:0.0}s", inserted, totalCount, elapsed.TotalSeconds);
            }
        }
    }
}