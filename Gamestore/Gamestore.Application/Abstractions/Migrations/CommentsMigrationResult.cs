namespace Gamestore.Application.Abstractions.Migrations;

public sealed class CommentsMigrationResult
{
    public int TotalFromSql { get; init; }

    public int UpsertedToMongo { get; init; }

    public int ModifiedInMongo { get; init; }

    public int Processed { get; init; }
}