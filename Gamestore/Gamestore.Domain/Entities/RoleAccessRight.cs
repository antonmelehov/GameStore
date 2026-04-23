namespace Gamestore.Domain.Entities;

public class RoleAccessRight
{
    public Guid RoleId { get; set; }

    public Role Role { get; set; } = null!;

    public Guid AccessRightId { get; set; }

    public AccessRight AccessRight { get; set; } = null!;
}