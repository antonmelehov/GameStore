using Gamestore.Application.Features.Payments.Dto;

namespace Gamestore.Application.Abstractions.Integration;

public interface IPaymentGatewayClient
{
    Task<IBoxPaymentResponse> PayByIBoxAsync(Guid userId, Guid orderId, decimal sum, CancellationToken ct = default);

    Task PayByVisaAsync(VisaPaymentModel model, decimal sum, CancellationToken ct = default);
}