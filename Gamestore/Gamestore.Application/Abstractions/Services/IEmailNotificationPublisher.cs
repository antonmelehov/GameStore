using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Services;

public interface IEmailNotificationPublisher
{
    Task PublishOrderStatusChangedAsync(AppUser user, Order order, CancellationToken ct = default);
}