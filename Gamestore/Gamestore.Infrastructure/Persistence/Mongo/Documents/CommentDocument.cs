using MongoDB.Bson.Serialization.Attributes;

namespace Gamestore.Infrastructure.Persistence.Mongo.Documents;

public sealed class CommentDocument
{
    [BsonId]
    public Guid Id { get; set; }

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("body")]
    public string Body { get; set; } = string.Empty;

    [BsonElement("gameId")]
    public Guid GameId { get; set; }

    [BsonElement("parentCommentId")]
    [BsonIgnoreIfNull]
    public Guid? ParentCommentId { get; set; }

    [BsonElement("isQuote")]
    public bool IsQuote { get; set; }

    [BsonElement("isDeleted")]
    public bool IsDeleted { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }
}