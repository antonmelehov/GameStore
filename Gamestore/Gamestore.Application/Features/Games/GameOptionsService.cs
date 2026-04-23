using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Games.Options;

namespace Gamestore.Application.Features.Games;

public sealed class GameOptionsService : IGameOptionsService
{
    public IReadOnlyList<string> GetPaginationOptions() => GamePaginationOptions.AllOptions;

    public IReadOnlyList<string> GetSortingOptions() => GameSortingOptions.AllOptions;

    public IReadOnlyList<string> GetPublishDateOptions() => GamePublishDateOptions.AllOptions;
}