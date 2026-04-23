using FluentValidation;
using Gamestore.Application.Features.Payments.Dto;

namespace Gamestore.Application.Features.Payments.Validation;

public sealed class PaymentRequestValidator : AbstractValidator<PaymentRequest>
{
    private static readonly string[] AllowedMethods = ["Bank", "IBox terminal", "Visa"];

    public PaymentRequestValidator()
    {
        RuleFor(x => x.Method)
            .NotEmpty()
            .Must(m => AllowedMethods.Contains(m))
            .WithMessage("Payment method is not supported.");

        When(x => string.Equals(x.Method, "Visa", StringComparison.Ordinal), () =>
        {
            RuleFor(x => x.Model)
                .NotNull()
                .WithMessage("Model is required for Visa payment.");

            When(x => x.Model is not null, () =>
            {
                RuleFor(x => x.Model!.Holder)
                    .NotEmpty()
                    .MaximumLength(100);

                RuleFor(x => x.Model!.CardNumber)
                    .NotEmpty()
                    .MinimumLength(12)
                    .MaximumLength(19);

                RuleFor(x => x.Model!.MonthExpire)
                    .InclusiveBetween(1, 12);

                RuleFor(x => x.Model!.YearExpire)
                    .GreaterThanOrEqualTo(DateTime.UtcNow.Year);

                RuleFor(x => x.Model!.Cvv2)
                    .InclusiveBetween(100, 999);
            });
        });
    }
}