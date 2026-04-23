namespace Gamestore.Application.Abstractions.Storage;

public sealed record ImageUploadResult(
    string BlobName,
    string? ETag,
    DateTimeOffset? LastModified);