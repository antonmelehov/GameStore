using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Games.Filtering;

public sealed class GenreFilterStep(IReadOnlyCollection<Guid>? genreIds) : IFilterQueryStep<Game>
{
    private readonly List<Guid> _genreIds = genreIds?.Distinct().ToList() ?? [];

    public IQueryable<Game> Apply(IQueryable<Game> query)
    {
        if (_genreIds.Count == 0)
        {
            return query;
        }

        return query.Where(g => g.GameGenres.Any(gg => _genreIds.Contains(gg.GenreId)));
    }
}