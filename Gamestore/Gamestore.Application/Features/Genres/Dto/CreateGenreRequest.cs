namespace Gamestore.Application.Features.Genres.Dto;

public sealed class CreateGenreRequest
{
    public string Name { get; init; } = null!;

    public Guid? ParentGenreId { get; init; }
}