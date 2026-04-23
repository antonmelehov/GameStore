using Gamestore.Application.Abstractions.Migrations;

namespace Gamestore.WebApi.Infrastructure.Migrations;

public static class MigrationRunner
{
    private const string CommentsMigrationFlag = "--run-comments-migration";

    public static async Task<bool> TryRunAsync(WebApplication app, string[] args, CancellationToken ct = default)
    {
        if (!args.Contains(CommentsMigrationFlag, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("MigrationRunner");

        logger.LogInformation("Migration flag detected: {Flag}. Starting comments migration...", CommentsMigrationFlag);

        var migrator = scope.ServiceProvider.GetRequiredService<ICommentsMigrationService>();
        var result = await migrator.MigrateCommentsAsync(ct);

        logger.LogInformation(
            "Comments migration completed. TotalFromSql={TotalFromSql}, Processed={Processed}, Upserted={Upserted}, Modified={Modified}.",
            result.TotalFromSql,
            result.Processed,
            result.UpsertedToMongo,
            result.ModifiedInMongo);

        return true;
    }
}