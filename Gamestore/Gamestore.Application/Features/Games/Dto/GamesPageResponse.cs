namespace Gamestore.Application.Features.Games.Dto;

public sealed class GamesPageResponse
{
    public IReadOnlyList<GameResponse> Games { get; set; } = [];

    public int TotalPages { get; set; }

    public int CurrentPage { get; set; }
}