using FluentValidation;
using Gamestore.Application.Features.Comments.Dto;

namespace Gamestore.Application.Features.Comments.Validation;

public sealed class AddCommentRequestValidator : AbstractValidator<AddCommentRequest>
{
    public AddCommentRequestValidator()
    {
        RuleFor(x => x.Comment).NotNull();

        When(x => x.Comment is not null, () =>
        {
            RuleFor(x => x.Comment!.Body)
                .NotEmpty()
                .MinimumLength(1)
                .MaximumLength(1000);
        });

        RuleFor(x => x.Action)
            .Must(IsValidAction)
            .WithMessage("Action must be either 'Reply', 'Quote' or null.");

        When(x => !string.IsNullOrWhiteSpace(x.Action), () =>
        {
            RuleFor(x => x.ParentId)
                .NotEmpty()
                .WithMessage("ParentId must be provided when action is specified.");
        });
    }

    private static bool IsValidAction(string? action)
    {
        if (string.IsNullOrWhiteSpace(action))
        {
            return true;
        }

        return string.Equals(action, "Reply", StringComparison.OrdinalIgnoreCase) || string.Equals(action, "Quote", StringComparison.OrdinalIgnoreCase);
    }
}