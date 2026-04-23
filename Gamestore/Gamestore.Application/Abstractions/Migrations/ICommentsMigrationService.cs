namespace Gamestore.Application.Abstractions.Migrations;

public interface ICommentsMigrationService
{
    Task<CommentsMigrationResult> MigrateCommentsAsync(CancellationToken ct = default);
}