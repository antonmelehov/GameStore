namespace Gamestore.Application.Features.Payments;

public sealed class PaymentOptions
{
    public int BankInvoiceValidityDays { get; init; } = 3;

    public int MaxRetries { get; init; } = 3;

    public string MicroserviceBaseUrl { get; init; } = string.Empty;

    public List<PaymentMethodOptions> Methods { get; init; } = [];
}