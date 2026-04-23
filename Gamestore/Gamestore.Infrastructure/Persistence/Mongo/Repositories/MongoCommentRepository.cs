using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Gamestore.Infrastructure.Options;
using Gamestore.Infrastructure.Persistence.Mongo.Documents;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Gamestore.Infrastructure.Persistence.Mongo.Repositories;

public sealed class MongoCommentRepository : ICommentRepository
{
    private readonly IMongoCollection<CommentDocument> _comments;

    public MongoCommentRepository(IMongoDatabase database, IOptions<MongoOptions> options)
    {
        var collectionName = options.Value.CommentsCollectionName;

        if (string.IsNullOrWhiteSpace(collectionName))
        {
            throw new InvalidOperationException("Mongo comments collection name is not configured.");
        }

        _comments = database.GetCollection<CommentDocument>(collectionName);
    }

    public async Task AddAsync(Comment comment, CancellationToken ct = default)
    {
        EnsureNotNull(comment);

        var doc = ToDocument(comment);
        await _comments.InsertOneAsync(doc, cancellationToken: ct);
    }

    public async Task UpdateAsync(Comment comment, CancellationToken ct = default)
    {
        EnsureNotNull(comment);

        var update = Builders<CommentDocument>.Update
            .Set(x => x.Name, comment.Name)
            .Set(x => x.Body, comment.Body)
            .Set(x => x.GameId, comment.GameId)
            .Set(x => x.ParentCommentId, comment.ParentCommentId)
            .Set(x => x.IsQuote, comment.IsQuote)
            .Set(x => x.IsDeleted, comment.IsDeleted)
            .Set(x => x.CreatedAt, comment.CreatedAt);

        await _comments.UpdateOneAsync(
            x => x.Id == comment.Id,
            update,
            cancellationToken: ct);
    }

    public async Task<Comment?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var doc = await _comments.Find(x => x.Id == id).FirstOrDefaultAsync(ct);
        return doc is null ? null : ToDomain(doc);
    }

    public async Task<IReadOnlyList<Comment>> GetByGameIdAsync(Guid gameId, CancellationToken ct = default)
    {
        var docs = await _comments
            .Find(x => x.GameId == gameId)
            .SortBy(x => x.CreatedAt)
            .ToListAsync(ct);

        return [.. docs.Select(ToDomain)];
    }

    public async Task<IReadOnlyList<Comment>> GetChildrenByParentIdAsync(Guid parentCommentId, CancellationToken ct = default)
    {
        var docs = await _comments
            .Find(x => x.ParentCommentId == parentCommentId)
            .ToListAsync(ct);

        return [.. docs.Select(ToDomain)];
    }

    public async Task<long> SoftDeleteQuoteChildrenAsync(Guid parentCommentId, string deletedText, CancellationToken ct = default)
    {
        var filter = Builders<CommentDocument>.Filter.Eq(x => x.ParentCommentId, parentCommentId) &
                     Builders<CommentDocument>.Filter.Eq(x => x.IsQuote, true);

        var update = Builders<CommentDocument>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.Body, deletedText);

        var result = await _comments.UpdateManyAsync(filter, update, cancellationToken: ct);
        return result.ModifiedCount;
    }

    private static CommentDocument ToDocument(Comment c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Body = c.Body,
        GameId = c.GameId,
        ParentCommentId = c.ParentCommentId,
        IsQuote = c.IsQuote,
        IsDeleted = c.IsDeleted,
        CreatedAt = c.CreatedAt,
    };

    private static Comment ToDomain(CommentDocument d) => new()
    {
        Id = d.Id,
        Name = d.Name,
        Body = d.Body,
        GameId = d.GameId,
        ParentCommentId = d.ParentCommentId,
        IsQuote = d.IsQuote,
        IsDeleted = d.IsDeleted,
        CreatedAt = d.CreatedAt,

        Game = null!,
        ParentComment = null,
        ChildComments = [],
    };

    private static void EnsureNotNull(Comment comment)
    {
        ArgumentNullException.ThrowIfNull(comment);
    }
}
