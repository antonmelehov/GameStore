namespace Gamestore.Application.Features.Games.Options;

public static class GamePaginationOptions
{
    public const string Ten = "10";
    public const string Twenty = "20";
    public const string Fifty = "50";
    public const string Hundred = "100";
    public const string All = "all";

    public static readonly string[] AllOptions = [Ten, Twenty, Fifty, Hundred, All];
}