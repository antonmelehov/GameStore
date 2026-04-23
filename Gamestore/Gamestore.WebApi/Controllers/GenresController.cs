using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Genres.Dto;
using Gamestore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/genres")]
[Authorize]
public sealed class GenresController(IGenreService genres, IGameService games) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = DefaultAccessRights.CreateGenre)]
    [ProducesResponseType(typeof(GenreResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateGenreRequest request, CancellationToken ct)
    {
        var created = await genres.CreateAsync(request, ct);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut]
    [Authorize(Policy = DefaultAccessRights.UpdateGenre)]
    [ProducesResponseType(typeof(GenreResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update([FromBody] UpdateGenreRequest request, CancellationToken ct)
    {
        var updated = await genres.UpdateAsync(request, ct);

        return Ok(updated);
    }

    [HttpGet]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<IReadOnlyList<GenreResponse>>> GetAll(CancellationToken ct)
        => Ok(await genres.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<GenreResponse>> GetById(Guid id, CancellationToken ct)
    {
        var genre = await genres.GetByIdAsync(id, ct);
        return genre is null ? NotFound() : Ok(genre);
    }

    [HttpGet("{id:guid}/genres")]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<IReadOnlyList<GenreResponse>>> GetChildren(Guid id, CancellationToken ct)
        => Ok(await genres.GetChildrenAsync(id, ct));

    [HttpGet("{id:guid}/games")]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<IReadOnlyList<GameResponse>>> GetGamesByGenre(Guid id, CancellationToken ct)
        => Ok(await games.GetByGenreIdAsync(id, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.DeleteGenre)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await genres.DeleteAsync(id, ct);

        return NoContent();
    }
}