namespace Gamestore.Domain.Entities;

public class UserRole
{
    public Guid AppUserId { get; set; }

    public AppUser User { get; set; } = null!;

    public Guid RoleId { get; set; }

    public Role Role { get; set; } = null!;
}