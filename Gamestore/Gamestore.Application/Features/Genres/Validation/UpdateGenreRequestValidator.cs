using FluentValidation;
using Gamestore.Application.Features.Genres.Dto;

namespace Gamestore.Application.Features.Genres.Validation;

public sealed class UpdateGenreRequestValidator : AbstractValidator<UpdateGenreRequest>
{
    public UpdateGenreRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);
    }
}