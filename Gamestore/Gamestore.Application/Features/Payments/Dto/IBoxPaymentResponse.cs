namespace Gamestore.Application.Features.Payments.Dto;

public sealed class IBoxPaymentResponse
{
    public Guid UserId { get; set; }

    public Guid OrderId { get; set; }

    public DateTime PaymentDate { get; set; }

    public decimal Sum { get; set; }
}