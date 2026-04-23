using Gamestore.Application.Abstractions.Migrations;
using Gamestore.Infrastructure.Options;
using Gamestore.Infrastructure.Persistence.Mongo.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Gamestore.Infrastructure.Persistence.Mongo.Migrations;

public sealed class CommentsMigrationService : ICommentsMigrationService
{
    private const int BatchSize = 500;

    private readonly AppDbContext _db;
    private readonly IMongoCollection<CommentDocument> _collection;
    private readonly ILogger<CommentsMigrationService> _logger;

    public CommentsMigrationService(
        AppDbContext db,
        IMongoDatabase mongoDatabase,
        IOptions<MongoOptions> mongoOptions,
        ILogger<CommentsMigrationService> logger)
    {
        _db = db;
        _logger = logger;

        var collectionName = mongoOptions.Value.CommentsCollectionName;

        if (string.IsNullOrWhiteSpace(collectionName))
        {
            throw new InvalidOperationException("Mongo comments collection name is not configured.");
        }

        _collection = mongoDatabase.GetCollection<CommentDocument>(collectionName);
    }

    public async Task<CommentsMigrationResult> MigrateCommentsAsync(CancellationToken ct = default)
    {
        var sqlComments = await _db.Comments
            .AsNoTracking()
            .Select(c => new CommentDocument
            {
                Id = c.Id,
                Name = c.Name,
                Body = c.Body,
                GameId = c.GameId,
                ParentCommentId = c.ParentCommentId,
                IsQuote = c.IsQuote,
                IsDeleted = c.IsDeleted,
                CreatedAt = c.CreatedAt,
            })
            .ToListAsync(ct);

        var total = sqlComments.Count;
        _logger.LogInformation("Starting comments migration: {Total} comments read from SQL.", total);

        var processed = 0;
        var totalUpserts = 0;
        var totalModified = 0;

        foreach (var batch in Batch(sqlComments, BatchSize))
        {
            ct.ThrowIfCancellationRequested();

            var models = new List<WriteModel<CommentDocument>>(batch.Count);

            foreach (var doc in batch)
            {
                var filter = Builders<CommentDocument>.Filter.Eq(x => x.Id, doc.Id);
                models.Add(new ReplaceOneModel<CommentDocument>(filter, doc) { IsUpsert = true });
            }

            var result = await _collection.BulkWriteAsync(
                models,
                new BulkWriteOptions { IsOrdered = false },
                ct);

            processed += batch.Count;
            totalUpserts += result.Upserts.Count;
            totalModified += (int)result.ModifiedCount;

            _logger.LogInformation(
                "Migrated batch: processed {Processed}/{Total}, upserted {Upserts}, modified {Modified}.",
                processed,
                total,
                result.Upserts.Count,
                result.ModifiedCount);
        }

        _logger.LogInformation(
            "Comments migration completed: total={Total}, processed={Processed}, upserted={Upserts}, modified={Modified}.",
            total,
            processed,
            totalUpserts,
            totalModified);

        return new CommentsMigrationResult
        {
            TotalFromSql = total,
            Processed = processed,
            UpsertedToMongo = totalUpserts,
            ModifiedInMongo = totalModified,
        };
    }

    private static IEnumerable<List<T>> Batch<T>(List<T> items, int size)
    {
        for (var i = 0; i < items.Count; i += size)
        {
            var count = Math.Min(size, items.Count - i);
            var chunk = new List<T>(count);

            for (var j = 0; j < count; j++)
            {
                chunk.Add(items[i + j]);
            }

            yield return chunk;
        }
    }
}
