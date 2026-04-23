namespace Gamestore.Application.Features.Games.Dto;

public sealed class UpdateGameRequest
{
    public UpdateGameDto Game { get; init; } = null!;

    public IReadOnlyList<Guid> Genres { get; init; } = [];

    public IReadOnlyList<Guid> Platforms { get; init; } = [];

    public Guid Publisher { get; init; }

    public string? Image { get; init; }
}