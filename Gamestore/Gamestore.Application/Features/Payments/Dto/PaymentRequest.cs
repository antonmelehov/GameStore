namespace Gamestore.Application.Features.Payments.Dto;

public sealed class PaymentRequest
{
    public string Method { get; set; } = string.Empty;

    public VisaPaymentModel? Model { get; set; }
}