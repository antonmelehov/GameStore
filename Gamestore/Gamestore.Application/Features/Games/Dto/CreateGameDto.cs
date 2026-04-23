namespace Gamestore.Application.Features.Games.Dto;

public sealed class CreateGameDto
{
    public string Name { get; init; } = null!;

    public string? Key { get; init; }

    public string? Description { get; init; }

    public double Price { get; init; }

    public int UnitInStock { get; init; }

    public int Discount { get; init; }
}