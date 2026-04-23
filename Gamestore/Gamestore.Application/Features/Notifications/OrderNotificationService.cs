using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Gamestore.Application.Features.Notifications;

public sealed class OrderNotificationService(
    IUnitOfWork uow,
    IEmailNotificationPublisher emailPublisher,
    ISmsNotificationSender smsSender,
    IPushNotificationSender pushSender,
    ILogger<OrderNotificationService> logger) : IOrderNotificationService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IEmailNotificationPublisher _emailPublisher = emailPublisher;
    private readonly ISmsNotificationSender _smsSender = smsSender;
    private readonly IPushNotificationSender _pushSender = pushSender;
    private readonly ILogger<OrderNotificationService> _logger = logger;

    public async Task NotifyOrderStatusChangedAsync(Order order, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        var managerIds = await _uow.UserRoles.GetActiveUserIdsByRoleNameAsync(DefaultRoles.Manager, ct);

        var recipientIds = managerIds
            .Append(order.CustomerId)
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();

        if (recipientIds.Length == 0)
        {
            return;
        }

        var users = await _uow.AppUsers.GetActiveByIdsAsync(recipientIds, ct);
        if (users.Count == 0)
        {
            return;
        }

        var methodsByUserId = await _uow.UserNotificationMethods.GetByUserIdsAsync(recipientIds, ct);

        foreach (var user in users)
        {
            if (!methodsByUserId.TryGetValue(user.Id, out var methods) || methods.Count == 0)
            {
                continue;
            }

            var distinctMethods = methods
                .Distinct()
                .ToArray();

            foreach (var method in distinctMethods)
            {
                await TrySendAsync(method, user, order, ct);
            }
        }
    }

    private async Task TrySendAsync(NotificationMethodType method, AppUser user, Order order, CancellationToken ct)
    {
        try
        {
            switch (method)
            {
                case NotificationMethodType.Email:
                    await _emailPublisher.PublishOrderStatusChangedAsync(user, order, ct);
                    break;

                case NotificationMethodType.Sms:
                    await _smsSender.SendOrderStatusChangedAsync(user, order, ct);
                    break;

                case NotificationMethodType.Push:
                    await _pushSender.SendOrderStatusChangedAsync(user, order, ct);
                    break;

                default:
                    _logger.LogWarning(
                        "Skipping unsupported notification method '{Method}' for user {UserId} and order {OrderId}.",
                        method,
                        user.Id,
                        order.Id);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send {Method} notification for user {UserId} and order {OrderId} with status {OrderStatus}.",
                method,
                user.Id,
                order.Id,
                order.Status);
        }
    }
}