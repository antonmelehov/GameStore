namespace Gamestore.Domain.Entities;

public sealed class UserBan
{
    public Guid Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    public DateTime? BannedUntil { get; set; }
}