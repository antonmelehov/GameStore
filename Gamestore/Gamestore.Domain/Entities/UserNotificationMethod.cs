namespace Gamestore.Domain.Entities;

public class UserNotificationMethod
{
    public Guid Id { get; set; }

    public Guid AppUserId { get; set; }

    public NotificationMethodType NotificationMethod { get; set; }

    public AppUser AppUser { get; set; } = null!;
}