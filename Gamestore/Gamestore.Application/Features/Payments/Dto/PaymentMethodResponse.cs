namespace Gamestore.Application.Features.Payments.Dto;

public sealed class PaymentMethodResponse
{
    public List<PaymentMethodDto> PaymentMethods { get; set; } = [];
}