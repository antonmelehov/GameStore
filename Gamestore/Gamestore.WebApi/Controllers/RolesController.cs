using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Roles.Dto;
using Gamestore.Application.Features.Users.Dto;
using Gamestore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize]
public sealed class RolesController(IRoleManagementService roles) : ControllerBase
{
    private readonly IRoleManagementService _roles = roles;

    [HttpGet]
    [ProducesResponseType(typeof(List<RoleResponse>), StatusCodes.Status200OK)]
    public Task<List<RoleResponse>> GetAll(CancellationToken ct)
        => _roles.GetAllAsync(ct);

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<RoleResponse> GetById([FromRoute] Guid id, CancellationToken ct)
        => _roles.GetByIdAsync(id, ct);

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.DeleteRole)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
    {
        await _roles.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("permissions")]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    public Task<List<string>> GetAccessRights(CancellationToken ct)
        => _roles.GetAccessRightsAsync(ct);

    [HttpGet("{id:guid}/permissions")]
    [ProducesResponseType(typeof(List<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<List<string>> GetRoleAccessRights([FromRoute] Guid id, CancellationToken ct)
        => _roles.GetRoleAccessRightsAsync(id, ct);

    [HttpPost]
    [Authorize(Policy = DefaultAccessRights.CreateRole)]
    [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<RoleResponse> Create([FromBody] CreateRoleRequest request, CancellationToken ct)
        => _roles.CreateAsync(request, ct);

    [HttpPut]
    [Authorize(Policy = DefaultAccessRights.UpdateRole)]
    [ProducesResponseType(typeof(RoleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<RoleResponse> Update([FromBody] UpdateRoleRequest request, CancellationToken ct)
        => _roles.UpdateAsync(request, ct);
}
