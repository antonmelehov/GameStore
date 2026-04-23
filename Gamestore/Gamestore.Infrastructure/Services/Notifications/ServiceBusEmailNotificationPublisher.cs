using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Notifications.Dto;
using Gamestore.Domain.Entities;
using Gamestore.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Gamestore.Infrastructure.Services.Notifications;

public sealed class ServiceBusEmailNotificationPublisher(
    ServiceBusClient client,
    IOptions<ServiceBusEmailOptions> options,
    ILogger<ServiceBusEmailNotificationPublisher> logger) : IEmailNotificationPublisher, IAsyncDisposable
{
    private readonly ILogger<ServiceBusEmailNotificationPublisher> _logger = logger;
    private readonly ServiceBusSender _sender = client.CreateSender(
        !string.IsNullOrWhiteSpace(options.Value.QueueName)
            ? options.Value.QueueName
            : throw new InvalidOperationException("Service Bus queue name is not configured."));

    public async Task PublishOrderStatusChangedAsync(AppUser user, Order order, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(order);

        var message = new EmailNotificationMessage
        {
            UserId = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            OrderId = order.Id,
            OrderStatus = order.Status,
            OccurredAtUtc = DateTime.UtcNow,
            NotificationType = EmailNotificationMessage.OrderStatusChangedNotificationType,
        };

        var payload = JsonSerializer.Serialize(message);

        var busMessage = new ServiceBusMessage(payload)
        {
            ContentType = "application/json",
            Subject = "order-status-changed",
            MessageId = message.CorrelationId,
            CorrelationId = message.CorrelationId,
        };

        busMessage.ApplicationProperties["OrderId"] = order.Id.ToString();
        busMessage.ApplicationProperties["UserId"] = user.Id.ToString();
        busMessage.ApplicationProperties["NotificationType"] = message.NotificationType;

        await _sender.SendMessageAsync(busMessage, ct);

        _logger.LogInformation(
            "Email notification message published. UserId={UserId}. OrderId={OrderId}. OrderStatus={OrderStatus}. CorrelationId={CorrelationId}.",
            user.Id,
            order.Id,
            order.Status,
            message.CorrelationId);
    }

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
    }
}