namespace Gamestore.Domain.Entities;

public class AccessRight
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public ICollection<RoleAccessRight> RoleAccessRights { get; set; } = [];
}