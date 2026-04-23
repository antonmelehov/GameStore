namespace Gamestore.Application.Abstractions.Storage;

public interface IGameImageStorage
{
    Task<ImageUploadResult> UploadAsync(string gameKey, byte[] content, string contentType, CancellationToken ct = default);

    Task<ImageReadResult?> GetAsync(string blobName, CancellationToken ct = default);

    Task DeleteAsync(string blobName, CancellationToken ct = default);

    Task<ImageMetadataResult?> GetMetadataAsync(string blobName, CancellationToken ct = default);
}
