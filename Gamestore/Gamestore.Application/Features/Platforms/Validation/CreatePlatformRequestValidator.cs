using FluentValidation;
using Gamestore.Application.Features.Platforms.Dto;

namespace Gamestore.Application.Features.Platforms.Validation;

public sealed class CreatePlatformRequestValidator : AbstractValidator<CreatePlatformRequest>
{
    public CreatePlatformRequestValidator()
    {
        RuleFor(x => x.Type)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(50);
    }
}