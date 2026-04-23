namespace Gamestore.Application.Features.Users.Dto;

public sealed class UpdateUserRequest
{
    public UpdateUserDto User { get; init; } = null!;

    public List<Guid> Roles { get; init; } = [];

    public string Password { get; init; } = string.Empty;

    public string ConfirmPassword { get; init; } = string.Empty;
}