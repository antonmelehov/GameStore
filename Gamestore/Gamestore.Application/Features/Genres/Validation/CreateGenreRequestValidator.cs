using FluentValidation;
using Gamestore.Application.Features.Genres.Dto;

namespace Gamestore.Application.Features.Genres.Validation;

public sealed class CreateGenreRequestValidator : AbstractValidator<CreateGenreRequest>
{
    public CreateGenreRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);
    }
}