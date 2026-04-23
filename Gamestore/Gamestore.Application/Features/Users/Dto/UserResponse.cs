namespace Gamestore.Application.Features.Users.Dto;

public sealed class UserResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;
}