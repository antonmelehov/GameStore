using FluentValidation;
using Gamestore.Application.Features.Users.Dto;

namespace Gamestore.Application.Features.Users.Validation;

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.User).NotNull();

        RuleFor(x => x.User.Id).NotEmpty();

        RuleFor(x => x.User.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.User.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(100);

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("ConfirmPassword must match Password.");

        RuleFor(x => x.Roles)
            .NotNull();
    }
}