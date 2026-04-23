using Gamestore.Infrastructure.Persistence.Mongo.Indexes;

namespace Gamestore.WebApi.Infrastructure.Mongo;

public sealed class CommentsIndexesHostedService(
    CommentsIndexesInitializer initializer,
    ILogger<CommentsIndexesHostedService> logger) : IHostedService
{
    private readonly CommentsIndexesInitializer _initializer = initializer;
    private readonly ILogger<CommentsIndexesHostedService> _logger = logger;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _initializer.EnsureCreatedAsync(cancellationToken);
        _logger.LogInformation("MongoDB comments indexes initialization completed.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}