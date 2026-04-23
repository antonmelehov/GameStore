namespace Gamestore.Application.Features.Games.Options;

public static class GamePublishDateOptions
{
    public const string LastWeek = "last week";
    public const string LastMonth = "last month";
    public const string LastYear = "last year";
    public const string TwoYears = "2 years";
    public const string ThreeYears = "3 years";

    public static readonly string[] AllOptions =
    [
        LastWeek,
        LastMonth,
        LastYear,
        TwoYears,
        ThreeYears
    ];
}