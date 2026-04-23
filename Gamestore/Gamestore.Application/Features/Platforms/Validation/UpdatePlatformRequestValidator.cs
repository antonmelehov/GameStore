using FluentValidation;
using Gamestore.Application.Features.Platforms.Dto;

namespace Gamestore.Application.Features.Platforms.Validation;

public sealed class UpdatePlatformRequestValidator : AbstractValidator<UpdatePlatformRequest>
{
    public UpdatePlatformRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Type)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50);
    }
}