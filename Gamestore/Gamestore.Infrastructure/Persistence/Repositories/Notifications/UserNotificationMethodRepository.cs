using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories.Notifications;

public sealed class UserNotificationMethodRepository(AppDbContext db) : IUserNotificationMethodRepository
{
    public async Task<IReadOnlyList<NotificationMethodType>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await db.UserNotificationMethods
            .Where(x => x.AppUserId == userId)
            .OrderBy(x => x.NotificationMethod)
            .Select(x => x.NotificationMethod)
            .ToListAsync(ct);
    }

    public async Task ReplaceAsync(Guid userId, IReadOnlyCollection<NotificationMethodType> methods, CancellationToken ct = default)
    {
        var existing = await db.UserNotificationMethods
            .Where(x => x.AppUserId == userId)
            .ToListAsync(ct);

        db.UserNotificationMethods.RemoveRange(existing);

        var distinctMethods = methods
            .Distinct()
            .ToArray();

        if (distinctMethods.Length == 0)
        {
            return;
        }

        var newLinks = distinctMethods.Select(method => new UserNotificationMethod
        {
            Id = Guid.NewGuid(),
            AppUserId = userId,
            NotificationMethod = method,
        });

        await db.UserNotificationMethods.AddRangeAsync(newLinks, ct);
    }

    public async Task<Dictionary<Guid, List<NotificationMethodType>>> GetByUserIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct = default)
    {
        var distinctUserIds = userIds
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();

        if (distinctUserIds.Length == 0)
        {
            return [];
        }

        var rows = await db.UserNotificationMethods
            .Where(x => distinctUserIds.Contains(x.AppUserId))
            .Select(x => new
            {
                x.AppUserId,
                x.NotificationMethod,
            })
            .AsNoTracking()
            .ToListAsync(ct);

        return rows
            .GroupBy(x => x.AppUserId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.NotificationMethod).ToList());
    }
}