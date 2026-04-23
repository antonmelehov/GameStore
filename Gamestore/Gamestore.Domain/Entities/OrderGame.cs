namespace Gamestore.Domain.Entities;

public sealed class OrderGame
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public int? Discount { get; set; }

    public Order Order { get; set; } = null!;

    public Game Product { get; set; } = null!;
}