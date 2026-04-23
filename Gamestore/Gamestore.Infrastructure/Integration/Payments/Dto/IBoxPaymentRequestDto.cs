namespace Gamestore.Infrastructure.Integration.Payments.Dto;

public sealed class IBoxPaymentRequestDto
{
    public decimal TransactionAmount { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    public string InvoiceNumber { get; set; } = string.Empty;
}