namespace Gamestore.Application.Features.Comments.Dto;

public sealed class BanUserRequest
{
    public string User { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;
}