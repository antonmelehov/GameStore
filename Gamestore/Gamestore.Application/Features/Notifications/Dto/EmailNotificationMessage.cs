using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Notifications.Dto;

public sealed class EmailNotificationMessage
{
    public const string OrderStatusChangedNotificationType = "order-status-changed";

    public Guid UserId { get; init; }

    public string Email { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public Guid OrderId { get; init; }

    public OrderStatus OrderStatus { get; init; }

    public DateTime OccurredAtUtc { get; init; }

    public string NotificationType { get; init; } = string.Empty;

    public string CorrelationId { get; init; } = Guid.NewGuid().ToString("N");
}