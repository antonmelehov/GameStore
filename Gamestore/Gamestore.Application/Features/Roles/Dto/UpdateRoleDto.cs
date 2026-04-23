namespace Gamestore.Application.Features.Roles.Dto;

public sealed class UpdateRoleDto
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;
}