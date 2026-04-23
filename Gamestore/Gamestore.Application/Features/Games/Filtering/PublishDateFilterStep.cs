using Gamestore.Application.Features.Games.Options;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Games.Filtering;

public sealed class PublishDateFilterStep(string? publishDate) : IFilterQueryStep<Game>
{
    private readonly string? _publishDate = publishDate;

    public IQueryable<Game> Apply(IQueryable<Game> query)
    {
        if (string.IsNullOrWhiteSpace(_publishDate))
        {
            return query;
        }

        var option = _publishDate.Trim();
        var now = DateTime.UtcNow;

        DateTime? thresholdUtc = option switch
        {
            GamePublishDateOptions.LastWeek => now.AddDays(-7),
            GamePublishDateOptions.LastMonth => now.AddMonths(-1),
            GamePublishDateOptions.LastYear => now.AddYears(-1),
            GamePublishDateOptions.TwoYears => now.AddYears(-2),
            GamePublishDateOptions.ThreeYears => now.AddYears(-3),
            _ => null,
        };

        if (thresholdUtc is null)
        {
            return query;
        }

        return query.Where(g => g.CreatedAt >= thresholdUtc.Value);
    }
}