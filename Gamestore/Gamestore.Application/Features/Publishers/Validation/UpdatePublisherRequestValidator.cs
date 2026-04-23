using FluentValidation;
using Gamestore.Application.Features.Publishers.Dto;

namespace Gamestore.Application.Features.Publishers.Validation;

public sealed class UpdatePublisherRequestValidator : AbstractValidator<UpdatePublisherRequest>
{
    public UpdatePublisherRequestValidator()
    {
        RuleFor(x => x.Publisher).NotNull();

        When(x => x.Publisher is not null, () =>
        {
            RuleFor(x => x.Publisher!.Id)
                .NotEmpty();

            RuleFor(x => x.Publisher!.CompanyName)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(200);

            RuleFor(x => x.Publisher!.HomePage)
                .MaximumLength(500)
                .When(x => !string.IsNullOrWhiteSpace(x.Publisher!.HomePage));

            RuleFor(x => x.Publisher!.HomePage!)
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .When(x => !string.IsNullOrWhiteSpace(x.Publisher!.HomePage))
                .WithMessage("HomePage must be a valid absolute URL.");
        });
    }
}