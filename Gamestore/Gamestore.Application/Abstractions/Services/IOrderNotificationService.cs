using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Services;

public interface IOrderNotificationService
{
    Task NotifyOrderStatusChangedAsync(Order order, CancellationToken ct = default);
}