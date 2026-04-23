namespace Gamestore.Application.Abstractions.Storage;

public sealed record ImageReadResult(
    Stream Content,
    string ContentType,
    long? ContentLength,
    string? ETag,
    DateTimeOffset? LastModified);