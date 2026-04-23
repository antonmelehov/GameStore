using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Services;

public interface INotificationPreferenceService
{
    IReadOnlyList<NotificationMethodType> GetSupportedNotificationMethods();

    Task<IReadOnlyList<NotificationMethodType>> GetCurrentUserNotificationMethodsAsync(CancellationToken ct = default);

    Task UpdateCurrentUserNotificationMethodsAsync(IReadOnlyCollection<NotificationMethodType> methods, CancellationToken ct = default);
}