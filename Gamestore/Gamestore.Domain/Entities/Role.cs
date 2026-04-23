namespace Gamestore.Domain.Entities;

public class Role
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<UserRole> UserRoles { get; set; } = [];

    public ICollection<RoleAccessRight> RoleAccessRights { get; set; } = [];
}