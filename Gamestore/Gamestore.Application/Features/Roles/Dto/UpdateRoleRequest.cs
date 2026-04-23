namespace Gamestore.Application.Features.Roles.Dto;

public sealed class UpdateRoleRequest
{
    public UpdateRoleDto? Role { get; init; }

    public List<string> AccessRights { get; init; } = [];
}