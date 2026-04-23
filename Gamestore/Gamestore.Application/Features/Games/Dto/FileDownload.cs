namespace Gamestore.Application.Features.Games.Dto;

public sealed class FileDownload
{
    public string FileName { get; init; } = null!;

    public byte[] Content { get; init; } = [];
}