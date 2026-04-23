namespace Gamestore.Domain.Entities;

public sealed class Genre
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public Guid? ParentGenreId { get; set; }

    public Genre? ParentGenre { get; set; }

    public ICollection<Genre> Children { get; set; } = [];

    public ICollection<GameGenre> GameGenres { get; set; } = [];
}