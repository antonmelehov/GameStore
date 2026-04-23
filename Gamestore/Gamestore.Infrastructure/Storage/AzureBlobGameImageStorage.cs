using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Gamestore.Application.Abstractions.Storage;
using Gamestore.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Gamestore.Infrastructure.Storage;

public sealed class AzureBlobGameImageStorage : IGameImageStorage
{
    private readonly BlobContainerClient _container;
    private readonly Lazy<Task> _ensureContainerExists;

    public AzureBlobGameImageStorage(BlobServiceClient serviceClient, IOptions<AzureBlobOptions> options)
    {
        var opts = options.Value;

        if (string.IsNullOrWhiteSpace(opts.ContainerName))
        {
            throw new InvalidOperationException(
                $"Azure Blob Storage is not configured. Set '{AzureBlobOptions.SectionName}:{nameof(AzureBlobOptions.ContainerName)}'.");
        }

        _container = serviceClient.GetBlobContainerClient(opts.ContainerName);

        _ensureContainerExists = new Lazy<Task>(() =>
            _container.CreateIfNotExistsAsync(PublicAccessType.None));
    }

    public async Task<ImageUploadResult> UploadAsync(
        string gameKey,
        byte[] content,
        string contentType,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(gameKey))
        {
            throw new ArgumentException("Game key is required.", nameof(gameKey));
        }

        if (content is null || content.Length == 0)
        {
            throw new ArgumentException("Image content is empty.", nameof(content));
        }

        if (string.IsNullOrWhiteSpace(contentType))
        {
            throw new ArgumentException("Content type is required.", nameof(contentType));
        }

        await EnsureContainerAsync(ct);

        var ext = GetFileExtension(contentType);
        var safeKey = SanitizeForPath(gameKey);

        var blobName = $"games/{safeKey}/{Guid.NewGuid():N}{ext}";
        var blob = _container.GetBlobClient(blobName);

        var uploadOptions = new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders
            {
                ContentType = contentType,
            },
        };

        Response<BlobContentInfo> result;
        using (var ms = new MemoryStream(content, writable: false))
        {
            result = await blob.UploadAsync(ms, uploadOptions, ct);
        }

        return new ImageUploadResult(
            BlobName: blobName,
            ETag: result.Value.ETag.ToString(),
            LastModified: result.Value.LastModified);
    }

    public async Task<ImageReadResult?> GetAsync(string blobName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(blobName))
        {
            return null;
        }

        await EnsureContainerAsync(ct);

        var blob = _container.GetBlobClient(blobName);

        var exists = await blob.ExistsAsync(ct);
        if (!exists.Value)
        {
            return null;
        }

        var download = await blob.DownloadStreamingAsync(cancellationToken: ct);

        return new ImageReadResult(
            Content: download.Value.Content,
            ContentType: download.Value.Details.ContentType ?? "application/octet-stream",
            ContentLength: download.Value.Details.ContentLength,
            ETag: download.Value.Details.ETag.ToString(),
            LastModified: download.Value.Details.LastModified);
    }

    public async Task DeleteAsync(string blobName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(blobName))
        {
            return;
        }

        await EnsureContainerAsync(ct);

        var blob = _container.GetBlobClient(blobName);

        await blob.DeleteIfExistsAsync(
            snapshotsOption: DeleteSnapshotsOption.IncludeSnapshots,
            cancellationToken: ct);
    }

    public async Task<ImageMetadataResult?> GetMetadataAsync(string blobName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(blobName))
        {
            return null;
        }

        await EnsureContainerAsync(ct);

        var blob = _container.GetBlobClient(blobName);

        var exists = await blob.ExistsAsync(ct);
        if (!exists.Value)
        {
            return null;
        }

        var props = await blob.GetPropertiesAsync(cancellationToken: ct);

        return new ImageMetadataResult(
            ContentType: props.Value.ContentType ?? "application/octet-stream",
            ContentLength: props.Value.ContentLength,
            ETag: props.Value.ETag.ToString(),
            LastModified: props.Value.LastModified);
    }

    private Task EnsureContainerAsync(CancellationToken ct)
        => _ensureContainerExists.Value.WaitAsync(ct);

    private static string GetFileExtension(string contentType)
    {
        return contentType.ToLowerInvariant() switch
        {
            "image/png" => ".png",
            "image/jpeg" => ".jpg",
            "image/jpg" => ".jpg",
            _ => throw new ArgumentException($"Unsupported content type '{contentType}'.", nameof(contentType)),
        };
    }

    private static string SanitizeForPath(string value)
    {
        return value.Trim().ToLowerInvariant();
    }
}