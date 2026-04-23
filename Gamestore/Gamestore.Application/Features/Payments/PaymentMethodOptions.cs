namespace Gamestore.Application.Features.Payments;

public sealed class PaymentMethodOptions
{
    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string ImageUrl { get; init; } = string.Empty;
}