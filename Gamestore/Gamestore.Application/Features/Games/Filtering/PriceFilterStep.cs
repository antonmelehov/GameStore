using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Games.Filtering;

public sealed class PriceFilterStep(decimal? minPrice, decimal? maxPrice) : IFilterQueryStep<Game>
{
    private readonly decimal? _minPrice = minPrice;
    private readonly decimal? _maxPrice = maxPrice;

    public IQueryable<Game> Apply(IQueryable<Game> query)
    {
        if (_minPrice.HasValue)
        {
            query = query.Where(g => g.Price >= _minPrice.Value);
        }

        if (_maxPrice.HasValue)
        {
            query = query.Where(g => g.Price <= _maxPrice.Value);
        }

        return query;
    }
}