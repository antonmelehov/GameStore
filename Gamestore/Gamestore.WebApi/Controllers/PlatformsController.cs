using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Platforms.Dto;
using Gamestore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/platforms")]
[Authorize]
public sealed class PlatformsController(IPlatformService platforms, IGameService games) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = DefaultAccessRights.CreatePlatform)]
    [ProducesResponseType(typeof(PlatformResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreatePlatformRequest request, CancellationToken ct)
    {
        var value = await platforms.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = value.Id }, value);
    }

    [HttpPut]
    [Authorize(Policy = DefaultAccessRights.UpdatePlatform)]
    [ProducesResponseType(typeof(PlatformResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update([FromBody] UpdatePlatformRequest request, CancellationToken ct)
    {
        var value = await platforms.UpdateAsync(request, ct);
        return Ok(value);
    }

    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<IReadOnlyList<PlatformResponse>>> GetAll(CancellationToken ct)
        => Ok(await platforms.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<PlatformResponse>> GetById(Guid id, CancellationToken ct)
    {
        var p = await platforms.GetByIdAsync(id, ct);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpGet("{id:guid}/games")]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<IReadOnlyList<GameResponse>>> GetGamesByPlatform(Guid id, CancellationToken ct)
        => Ok(await games.GetByPlatformIdAsync(id, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.DeletePlatform)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await platforms.DeleteAsync(id, ct);
        return NoContent();
    }
}