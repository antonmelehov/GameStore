using FluentValidation;
using Gamestore.Application.Features.Users.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Users.Validation;

public sealed class UpdateUserNotificationsRequestValidator : AbstractValidator<UpdateUserNotificationsRequest>
{
    public UpdateUserNotificationsRequestValidator()
    {
        RuleFor(x => x.Notifications)
            .NotNull();

        RuleForEach(x => x.Notifications)
            .Must(BeSupportedNotificationMethod)
            .WithMessage("Notification method '{PropertyValue}' is not supported.");
    }

    private static bool BeSupportedNotificationMethod(string method)
    {
        return NotificationMethodTypeExtensions.TryParseApiValue(method, out _);
    }
}