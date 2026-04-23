namespace Gamestore.Application.Features.Roles.Dto;

public sealed class CreateRoleRequest
{
    public CreateRoleDto? Role { get; init; }

    public List<string> AccessRights { get; init; } = [];
}