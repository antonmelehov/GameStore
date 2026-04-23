using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Games.Filtering;

public sealed class PlatformFilterStep(IReadOnlyCollection<Guid>? platformIds) : IFilterQueryStep<Game>
{
    private readonly List<Guid> _platformIds = platformIds?.Distinct().ToList() ?? [];

    public IQueryable<Game> Apply(IQueryable<Game> query)
    {
        if (_platformIds.Count == 0)
        {
            return query;
        }

        return query.Where(g => g.GamePlatforms.Any(gp => _platformIds.Contains(gp.PlatformId)));
    }
}