using Gamestore.Application.Features.Payments.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IPaymentService
{
    Task<PaymentMethodResponse> GetPaymentMethodsAsync(CancellationToken ct = default);

    Task<BankInvoiceResponse> PayByBankAsync(CancellationToken ct = default);

    Task<IBoxPaymentResponse> PayByIBoxAsync(CancellationToken ct = default);

    Task PayByVisaAsync(VisaPaymentModel model, CancellationToken ct = default);

    Task<PaymentExecutionResult> ProcessPaymentAsync(PaymentRequest request, CancellationToken ct = default);
}