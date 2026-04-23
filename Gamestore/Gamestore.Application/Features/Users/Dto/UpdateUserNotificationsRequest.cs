namespace Gamestore.Application.Features.Users.Dto;

public sealed class UpdateUserNotificationsRequest
{
    public IReadOnlyCollection<string> Notifications { get; init; } = [];
}