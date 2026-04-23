using Gamestore.Application.Abstractions.Statistics;
using Gamestore.WebApi.Options;
using Microsoft.Extensions.Options;

namespace Gamestore.WebApi.Middleware;

public sealed class TotalGamesCountHeaderMiddleware(IGameStatisticsService stats, IOptions<GameCountHeaderOptions> opts) : IMiddleware
{
    private readonly IGameStatisticsService _stats = stats;
    private readonly GameCountHeaderOptions _opts = opts.Value;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (_opts.Enabled)
        {
            context.Response.OnStarting(async () =>
            {
                if (context.Response.StatusCode is >= 200 and < 300)
                {
                    var count = await _stats.GetTotalGamesCountAsync(context.RequestAborted);
                    context.Response.Headers[_opts.HeaderName] = count.ToString();
                }
            });
        }

        await next(context);

        if (_opts.Enabled &&
            context.Response.StatusCode is >= 200 and < 300 &&
            !context.Response.HasStarted &&
            !context.Response.Headers.ContainsKey(_opts.HeaderName))
        {
            var count = await _stats.GetTotalGamesCountAsync(context.RequestAborted);
            context.Response.Headers[_opts.HeaderName] = count.ToString();
        }
    }
}