namespace Gamestore.Application.Features.Orders.Dto;

public sealed class OrderResponse
{
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public DateTime? Date { get; set; }
}