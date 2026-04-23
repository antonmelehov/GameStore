using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Infrastructure.Options;
using Gamestore.Infrastructure.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Moq;

namespace Gamestore.Tests.Infrastructure;

public class GameStatisticsServiceTests
{
    [Fact]
    public async Task UsesCacheWhenEnabled()
    {
        var repo = new Mock<IGameRepository>(MockBehavior.Strict);
        var uow = new Mock<IUnitOfWork>(MockBehavior.Strict);
        uow.SetupGet(u => u.Games).Returns(repo.Object);

        var cache = new MemoryCache(new MemoryCacheOptions());
        var opts = Options.Create(new GameStatisticsOptions { EnableCaching = true, CacheTtl = TimeSpan.FromMinutes(1) });

        var svc = new GameStatisticsService(uow.Object, cache, opts);

        repo.SetupSequence(r => r.CountAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(2)
            .ReturnsAsync(999);

        var first = await svc.GetTotalGamesCountAsync();
        var second = await svc.GetTotalGamesCountAsync();

        Assert.Equal(2, first);
        Assert.Equal(2, second);
        repo.Verify(r => r.CountAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CallsRepoEachTimeWhenCacheDisabled()
    {
        var repo = new Mock<IGameRepository>(MockBehavior.Strict);
        var uow = new Mock<IUnitOfWork>(MockBehavior.Strict);
        uow.SetupGet(u => u.Games).Returns(repo.Object);

        var cache = new MemoryCache(new MemoryCacheOptions());
        var opts = Options.Create(new GameStatisticsOptions { EnableCaching = false, CacheTtl = TimeSpan.FromMinutes(1) });

        var svc = new GameStatisticsService(uow.Object, cache, opts);

        repo.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(5);

        var firstGamesCount = await svc.GetTotalGamesCountAsync();
        var secondGamesCount = await svc.GetTotalGamesCountAsync();

        Assert.Equal(5, firstGamesCount);
        Assert.Equal(5, secondGamesCount);
        repo.Verify(r => r.CountAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task ReturnsCorrectValue()
    {
        var repo = new Mock<IGameRepository>(MockBehavior.Strict);
        var uow = new Mock<IUnitOfWork>(MockBehavior.Strict);
        uow.SetupGet(u => u.Games).Returns(repo.Object);

        var cache = new MemoryCache(new MemoryCacheOptions());
        var opts = Options.Create(new GameStatisticsOptions { EnableCaching = true, CacheTtl = TimeSpan.FromMinutes(1) });

        var svc = new GameStatisticsService(uow.Object, cache, opts);

        repo.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(3);

        var gamesCount = await svc.GetTotalGamesCountAsync();
        Assert.Equal(3, gamesCount);
    }
}
