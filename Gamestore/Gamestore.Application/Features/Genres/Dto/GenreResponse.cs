namespace Gamestore.Application.Features.Genres.Dto;

public sealed class GenreResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = null!;

    public Guid? ParentGenreId { get; init; }
}