using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Comments.Dto;
using Gamestore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = DefaultAccessRights.BanUsers)]
public sealed class CommentsController(ICommentService commentService) : ControllerBase
{
    [HttpGet("ban/durations")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> GetBanDurations(CancellationToken ct)
    {
        var durations = await commentService.GetBanDurationsAsync(ct);
        return Ok(durations);
    }

    [HttpPost("ban")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> BanUser([FromBody] BanUserRequest request, CancellationToken ct)
    {
        await commentService.BanUserAsync(request, ct);
        return NoContent();
    }
}