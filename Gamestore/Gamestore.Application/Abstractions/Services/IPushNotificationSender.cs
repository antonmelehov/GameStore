using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Services;

public interface IPushNotificationSender
{
    Task SendOrderStatusChangedAsync(AppUser user, Order order, CancellationToken ct = default);
}