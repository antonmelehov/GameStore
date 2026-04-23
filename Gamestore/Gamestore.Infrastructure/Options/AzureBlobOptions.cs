namespace Gamestore.Infrastructure.Options;

public sealed class AzureBlobOptions
{
    public const string SectionName = "AzureBlob";

    public string ConnectionString { get; init; } = string.Empty;

    public string ContainerName { get; init; } = "game-images";
}