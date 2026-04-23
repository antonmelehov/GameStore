using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Games.Filtering;

public sealed class NameFilterStep(string? name) : IFilterQueryStep<Game>
{
    private readonly string? _name = name;

    public IQueryable<Game> Apply(IQueryable<Game> query)
    {
        if (string.IsNullOrWhiteSpace(_name))
        {
            return query;
        }

        var term = _name.Trim();
        if (term.Length < 3)
        {
            return query;
        }

        return query.Where(g => g.Name.Contains(term));
    }
}