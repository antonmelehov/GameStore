using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Games.Filtering;

public sealed class PublisherFilterStep(IReadOnlyCollection<Guid>? publisherIds) : IFilterQueryStep<Game>
{
    private readonly List<Guid> _publisherIds = publisherIds?.Distinct().ToList() ?? [];

    public IQueryable<Game> Apply(IQueryable<Game> query)
    {
        if (_publisherIds.Count == 0)
        {
            return query;
        }

        return query.Where(g => _publisherIds.Contains(g.PublisherId));
    }
}