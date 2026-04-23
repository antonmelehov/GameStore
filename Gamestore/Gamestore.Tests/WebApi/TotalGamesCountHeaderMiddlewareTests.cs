using Gamestore.Application.Abstractions.Statistics;
using Gamestore.WebApi.Middleware;
using Gamestore.WebApi.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Moq;

namespace Gamestore.Tests.WebApi;

public class TotalGamesCountHeaderMiddlewareTests
{
    private readonly Mock<IGameStatisticsService> _stats = new(MockBehavior.Strict);
    private readonly GameCountHeaderOptions _opts;
    private readonly TotalGamesCountHeaderMiddleware _sut;

    public TotalGamesCountHeaderMiddlewareTests()
    {
        _opts = new GameCountHeaderOptions
        {
            HeaderName = "x-total-number-of-games",
            Enabled = true,
            PathFilter = _ => true,
        };

        _sut = new TotalGamesCountHeaderMiddleware(_stats.Object, Options.Create(_opts));
    }

    [Fact]
    public async Task AddsHeaderFor2xxRegardlessOfPath()
    {
        _stats.Setup(s => s.GetTotalGamesCountAsync(It.IsAny<CancellationToken>()))
              .ReturnsAsync(42);

        var ctx = new DefaultHttpContext();
        ctx.Request.Path = "/swagger/index.html";
        RequestDelegate next = _ =>
        {
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        };

        await _sut.InvokeAsync(ctx, next);

        Assert.True(ctx.Response.Headers.TryGetValue("x-total-number-of-games", out var v));
        Assert.Equal("42", v.ToString());
        _stats.Verify(s => s.GetTotalGamesCountAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RemovesHeaderForNon2xx()
    {
        _stats.Setup(s => s.GetTotalGamesCountAsync(It.IsAny<CancellationToken>()))
              .ReturnsAsync(7);

        var ctx = new DefaultHttpContext();
        ctx.Request.Path = "/api/games";
        RequestDelegate next = _ =>
        {
            ctx.Response.StatusCode = StatusCodes.Status404NotFound;
            return Task.CompletedTask;
        };

        await _sut.InvokeAsync(ctx, next);

        Assert.False(ctx.Response.Headers.ContainsKey("x-total-number-of-games"));
        _stats.Verify(s => s.GetTotalGamesCountAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DisabledOptionDoesNotAddHeader()
    {
        var opts = new GameCountHeaderOptions
        {
            HeaderName = "x-total-number-of-games",
            Enabled = false,
            PathFilter = _ => true,
        };
        var sut = new TotalGamesCountHeaderMiddleware(_stats.Object, Options.Create(opts));

        var ctx = new DefaultHttpContext();
        ctx.Request.Path = "/api/games";
        RequestDelegate next = _ =>
        {
            ctx.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        };

        await sut.InvokeAsync(ctx, next);

        Assert.False(ctx.Response.Headers.ContainsKey("x-total-number-of-games"));
        _stats.Verify(s => s.GetTotalGamesCountAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
