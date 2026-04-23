using FluentValidation;
using Gamestore.Application.Features.Comments.Dto;

namespace Gamestore.Application.Features.Comments.Validation;

public sealed class BanUserRequestValidator : AbstractValidator<BanUserRequest>
{
    private static readonly string[] AllowedDurations =
    [
        "1 hour",
        "1 day",
        "1 week",
        "1 month",
        "permanent"
    ];

    public BanUserRequestValidator()
    {
        RuleFor(x => x.User)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);

        RuleFor(x => x.Duration)
            .NotEmpty()
            .Must(IsAllowedDuration)
            .WithMessage("Duration must be one of the following: 1 hour, 1 day, 1 week, 1 month, permanent.");
    }

    private static bool IsAllowedDuration(string duration)
    {
        return AllowedDurations.Contains(duration, StringComparer.OrdinalIgnoreCase);
    }
}