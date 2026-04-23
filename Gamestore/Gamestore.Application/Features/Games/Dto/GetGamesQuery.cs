using Gamestore.Application.Features.Games.Options;

namespace Gamestore.Application.Features.Games.Dto;

public sealed class GetGamesQuery
{
    public List<Guid> Genres { get; set; } = [];

    public List<Guid> Platforms { get; set; } = [];

    public List<Guid> Publishers { get; set; } = [];

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public string? PublishDate { get; set; }

    public string? Name { get; set; }

    public string? SortBy { get; set; }

    public int Page { get; set; } = 1;

    public string PageSize { get; set; } = GamePaginationOptions.Ten;
}