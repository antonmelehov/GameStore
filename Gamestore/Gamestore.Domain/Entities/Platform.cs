namespace Gamestore.Domain.Entities;

public sealed class Platform
{
    public Guid Id { get; set; }

    public string Type { get; set; } = null!;

    public ICollection<GamePlatform> GamePlatforms { get; set; } = [];
}