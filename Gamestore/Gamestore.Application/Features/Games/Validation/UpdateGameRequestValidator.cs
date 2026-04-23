using FluentValidation;
using Gamestore.Application.Abstractions.Images;
using Gamestore.Application.Features.Games.Dto;

namespace Gamestore.Application.Features.Games.Validation;

public sealed class UpdateGameRequestValidator : AbstractValidator<UpdateGameRequest>
{
    public UpdateGameRequestValidator(IDataUriImageDecoder decoder)
    {
        RuleFor(x => x.Game).NotNull();

        When(x => x.Game is not null, () =>
        {
            RuleFor(x => x.Game!.Id)
                .NotEmpty();

            RuleFor(x => x.Game!.Name)
                .NotEmpty()
                .MinimumLength(2)
                .MaximumLength(100);

            RuleFor(x => x.Game!.Key)
                .Matches("^[a-z0-9-]{3,80}$")
                .When(x => !string.IsNullOrWhiteSpace(x.Game!.Key));

            RuleFor(x => x.Game!.Price)
                .GreaterThan(0);

            RuleFor(x => x.Game!.UnitInStock)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Game!.Discount)
                .InclusiveBetween(0, 100);
        });

        RuleFor(x => x.Genres)
            .Must(list => list.Distinct().Count() == list.Count)
            .WithMessage("Genres must not contain duplicates.");

        RuleFor(x => x.Platforms)
            .Must(list => list.Distinct().Count() == list.Count)
            .WithMessage("Platforms must not contain duplicates.");

        RuleFor(x => x.Publisher)
            .NotEmpty();

        RuleFor(x => x.Image)
            .Must(img => decoder.TryDecode(img, out _, out _))
            .When(x => !string.IsNullOrWhiteSpace(x.Image))
            .WithMessage("Image must be a base64 data URI (data:image/png;base64,...) and use png or jpeg.");
    }
}