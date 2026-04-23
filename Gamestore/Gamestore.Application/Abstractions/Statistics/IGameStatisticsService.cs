namespace Gamestore.Application.Abstractions.Statistics;

public interface IGameStatisticsService
{
    Task<int> GetTotalGamesCountAsync(CancellationToken ct = default);
}