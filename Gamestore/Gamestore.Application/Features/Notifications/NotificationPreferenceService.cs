using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Notifications;

public class NotificationPreferenceService(
    IUnitOfWork uow,
    ICurrentUser currentUser) : INotificationPreferenceService
{
    private static readonly IReadOnlyList<NotificationMethodType> SupportedMethods =
    [
        NotificationMethodType.Sms,
        NotificationMethodType.Push,
        NotificationMethodType.Email,
    ];

    private readonly IUnitOfWork _uow = uow;
    private readonly ICurrentUser _currentUser = currentUser;

    public IReadOnlyList<NotificationMethodType> GetSupportedNotificationMethods() => SupportedMethods;

    public async Task<IReadOnlyList<NotificationMethodType>> GetCurrentUserNotificationMethodsAsync(CancellationToken ct = default)
    {
        var userId = GetCurrentUserIdOrThrow();

        return await _uow.UserNotificationMethods.GetByUserIdAsync(userId, ct);
    }

    public async Task UpdateCurrentUserNotificationMethodsAsync(IReadOnlyCollection<NotificationMethodType> methods, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(methods);

        var userId = GetCurrentUserIdOrThrow();

        var distinctMethods = methods
            .Distinct()
            .ToArray();

        await _uow.UserNotificationMethods.ReplaceAsync(userId, distinctMethods, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private Guid GetCurrentUserIdOrThrow()
    {
        var userId = _currentUser.UserId;

        if (userId is null || userId.Value == Guid.Empty)
        {
            throw new InvalidOperationException("User is not authenticated.");
        }

        return userId.Value;
    }
}