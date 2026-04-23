using System.Security.Claims;
using Gamestore.Application.Common.Auth;
using Gamestore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/diagnostics")]
public sealed class DiagnosticsController : ControllerBase
{
    [Authorize]
    [HttpGet("whoami")]
    public IActionResult WhoAmI()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var name = User.Identity?.Name;

        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();
        var perms = User.FindAll(AuthClaimTypes.Permission).Select(c => c.Value).ToArray();

        return Ok(new
        {
            ok = true,
            name,
            email,
            roles,
            permissions = perms,
        });
    }

    [Authorize(Policy = DefaultAccessRights.AddComment)]
    [HttpGet("can-add-comment")]
    public IActionResult CanAddComment()
        => Ok(new { ok = true });

    [Authorize(Policy = DefaultAccessRights.CreateUser)]
    [Authorize(Policy = DefaultAccessRights.UpdateUser)]
    [Authorize(Policy = DefaultAccessRights.DeleteUser)]
    [HttpGet("can-manage-users")]
    public IActionResult CanManageUsers()
        => Ok(new { ok = true });
}