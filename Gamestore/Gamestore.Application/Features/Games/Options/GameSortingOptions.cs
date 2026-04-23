namespace Gamestore.Application.Features.Games.Options;

public static class GameSortingOptions
{
    public const string MostPopular = "Most popular";
    public const string MostCommented = "Most commented";
    public const string PriceAsc = "Price ASC";
    public const string PriceDesc = "Price DESC";
    public const string New = "New";

    public static readonly string[] AllOptions =
    [
        MostPopular,
        MostCommented,
        PriceAsc,
        PriceDesc,
        New
    ];
}