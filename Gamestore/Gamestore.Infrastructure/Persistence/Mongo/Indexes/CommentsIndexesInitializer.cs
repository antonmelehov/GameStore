using Gamestore.Infrastructure.Options;
using Gamestore.Infrastructure.Persistence.Mongo.Documents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Gamestore.Infrastructure.Persistence.Mongo.Indexes;

public sealed class CommentsIndexesInitializer
{
    private readonly IMongoCollection<CommentDocument> _comments;
    private readonly ILogger<CommentsIndexesInitializer> _logger;

    public CommentsIndexesInitializer(
        IMongoDatabase database,
        IOptions<MongoOptions> options,
        ILogger<CommentsIndexesInitializer> logger)
    {
        _logger = logger;

        var collectionName = options.Value.CommentsCollectionName;

        if (string.IsNullOrWhiteSpace(collectionName))
        {
            throw new InvalidOperationException("Mongo comments collection name is not configured.");
        }

        _comments = database.GetCollection<CommentDocument>(collectionName);
    }

    public async Task EnsureCreatedAsync(CancellationToken ct = default)
    {
        var byGameAndCreatedAt = new CreateIndexModel<CommentDocument>(
            Builders<CommentDocument>.IndexKeys
                .Ascending(x => x.GameId)
                .Ascending(x => x.CreatedAt),
            new CreateIndexOptions { Name = "ix_comments_gameId_createdAt" });

        var byParentId = new CreateIndexModel<CommentDocument>(
            Builders<CommentDocument>.IndexKeys
                .Ascending(x => x.ParentCommentId),
            new CreateIndexOptions { Name = "ix_comments_parentCommentId" });

        await _comments.Indexes.CreateManyAsync(
            [byGameAndCreatedAt, byParentId],
            cancellationToken: ct);

        _logger.LogInformation("MongoDB comments indexes ensured.");
    }
}