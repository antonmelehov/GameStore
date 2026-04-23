using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Statistics;
using Gamestore.Infrastructure.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Gamestore.Infrastructure.Services;

public sealed class GameStatisticsService(IUnitOfWork uow, IMemoryCache cache, IOptions<GameStatisticsOptions> opts) : IGameStatisticsService
{
    private const string CacheKey = "gamestore:stats:total-games";
    private readonly IUnitOfWork _uow = uow;
    private readonly IMemoryCache _cache = cache;
    private readonly GameStatisticsOptions _opts = opts.Value;

    public async Task<int> GetTotalGamesCountAsync(CancellationToken ct = default)
    {
        if (!_opts.EnableCaching)
        {
            return await _uow.Games.CountAsync(ct);
        }

        if (_cache.TryGetValue(CacheKey, out int cached))
        {
            return cached;
        }

        var count = await _uow.Games.CountAsync(ct);
        _cache.Set(CacheKey, count, _opts.CacheTtl);
        return count;
    }
}