namespace Gamestore.Domain.Entities;

public class AppUser
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];

    public ICollection<UserNotificationMethod> UserNotificationMethods { get; set; } = [];
}