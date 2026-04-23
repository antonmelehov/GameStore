namespace Gamestore.Application.Features.Payments.Dto;

public sealed class BankInvoiceResponse
{
    public Guid UserId { get; set; }

    public Guid OrderId { get; set; }

    public DateTime CreationDate { get; set; }

    public DateTime ValidUntil { get; set; }

    public decimal Sum { get; set; }
}