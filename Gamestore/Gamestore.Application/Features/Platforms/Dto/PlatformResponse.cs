namespace Gamestore.Application.Features.Platforms.Dto;

public sealed class PlatformResponse
{
    public Guid Id { get; init; }

    public string Type { get; init; } = null!;
}