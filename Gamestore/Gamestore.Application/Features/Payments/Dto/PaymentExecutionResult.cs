namespace Gamestore.Application.Features.Payments.Dto;

public sealed class PaymentExecutionResult
{
    public int StatusCode { get; init; }

    public object? Body { get; init; }
}