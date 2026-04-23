namespace Gamestore.Domain.Entities;

public sealed class Publisher
{
    public Guid Id { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? HomePage { get; set; }

    public string? Description { get; set; }

    public ICollection<Game> Games { get; set; } = [];
}