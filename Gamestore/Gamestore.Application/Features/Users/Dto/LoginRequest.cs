namespace Gamestore.Application.Features.Users.Dto;

public sealed class LoginRequest
{
    public LoginModel Model { get; set; } = new();
}