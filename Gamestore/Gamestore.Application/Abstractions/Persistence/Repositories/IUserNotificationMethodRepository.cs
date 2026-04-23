using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IUserNotificationMethodRepository
{
    Task<IReadOnlyList<NotificationMethodType>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);

    Task ReplaceAsync(Guid userId, IReadOnlyCollection<NotificationMethodType> methods, CancellationToken ct = default);

    Task<Dictionary<Guid, List<NotificationMethodType>>> GetByUserIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct = default);
}