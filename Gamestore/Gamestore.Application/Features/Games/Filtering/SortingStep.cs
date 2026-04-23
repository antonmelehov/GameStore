using Gamestore.Application.Features.Games.Options;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Games.Filtering;

public sealed class SortingStep(string? sortBy) : ISortingQueryStep<Game>
{
    private readonly string? _sortBy = sortBy;

    public IQueryable<Game> Apply(IQueryable<Game> query)
    {
        if (string.IsNullOrWhiteSpace(_sortBy))
        {
            return query.OrderBy(g => g.Name);
        }

        var option = _sortBy.Trim();

        return option switch
        {
            GameSortingOptions.MostPopular => query.OrderByDescending(g => g.ViewCount).ThenBy(g => g.Name),

            GameSortingOptions.MostCommented => query.OrderByDescending(g => g.ActiveCommentsCount).ThenBy(g => g.Name),

            GameSortingOptions.PriceAsc => query.OrderBy(g => g.Price).ThenBy(g => g.Name),

            GameSortingOptions.PriceDesc => query.OrderByDescending(g => g.Price).ThenBy(g => g.Name),

            GameSortingOptions.New => query.OrderByDescending(g => g.CreatedAt).ThenBy(g => g.Name),

            _ => query.OrderBy(g => g.Name),
        };
    }
}