namespace Gamestore.Application.Abstractions.Storage;

public sealed record ImageMetadataResult(
    string ContentType,
    long? ContentLength,
    string? ETag,
    DateTimeOffset? LastModified);