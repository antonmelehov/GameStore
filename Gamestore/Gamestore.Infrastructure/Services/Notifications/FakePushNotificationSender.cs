using Gamestore.Application.Abstractions.Services;
using Gamestore.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Gamestore.Infrastructure.Services.Notifications;

public sealed class FakePushNotificationSender(
    ILogger<FakePushNotificationSender> logger) : IPushNotificationSender
{
    private readonly ILogger<FakePushNotificationSender> _logger = logger;

    public Task SendOrderStatusChangedAsync(AppUser user, Order order, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(order);

        _logger.LogInformation(
            "Fake notification sent. Channel={Channel}. RecipientUserId={UserId}. RecipientEmail={Email}. OrderId={OrderId}. OrderStatus={OrderStatus}.",
            NotificationMethodType.Push.ToApiValue(),
            user.Id,
            user.Email,
            order.Id,
            order.Status);

        return Task.CompletedTask;
    }
}