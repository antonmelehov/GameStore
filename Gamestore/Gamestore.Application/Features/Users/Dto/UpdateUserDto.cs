namespace Gamestore.Application.Features.Users.Dto;

public sealed class UpdateUserDto
{
    public Guid Id { get; init; }

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;
}