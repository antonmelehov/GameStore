namespace Gamestore.Application.Features.Users.Dto;

public sealed class UserAccessRequest
{
    public string TargetPage { get; init; } = string.Empty;

    public Guid? TargetId { get; init; }
}