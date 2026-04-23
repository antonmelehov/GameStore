using FluentValidation;
using Gamestore.Application.Features.Users.Dto;

namespace Gamestore.Application.Features.Users.Validation;

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.User).NotNull();

        RuleFor(x => x.User.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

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