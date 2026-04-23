using Gamestore.Application.Features.Games.Options;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Games.Filtering;

public sealed class PaginationStep(int page, string? pageSizeText) : IPaginationQueryStep<Game>
{
    private readonly int _page = page;
    private readonly string? _pageSizeText = pageSizeText;

    public IQueryable<Game> Apply(IQueryable<Game> query)
    {
        var pageSize = ResolvePageSize(_pageSizeText);

        if (pageSize <= 0)
        {
            return query;
        }

        var currentPage = _page <= 0 ? 1 : _page;
        var skip = (currentPage - 1) * pageSize;

        return query.Skip(skip).Take(pageSize);
    }

    private static int ResolvePageSize(string? pageSizeText)
    {
        if (string.IsNullOrWhiteSpace(pageSizeText))
        {
            return 10;
        }

        var normalized = pageSizeText.Trim();

        return normalized switch
        {
            GamePaginationOptions.Ten => 10,
            GamePaginationOptions.Twenty => 20,
            GamePaginationOptions.Fifty => 50,
            GamePaginationOptions.Hundred => 100,
            GamePaginationOptions.All => 0,
            _ => 10,
        };
    }
}