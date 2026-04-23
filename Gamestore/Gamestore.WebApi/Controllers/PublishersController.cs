using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Publishers.Dto;
using Gamestore.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/publishers")]
[Authorize]
public sealed class PublishersController(IPublisherService publishers) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = DefaultAccessRights.CreatePublisher)]
    [ProducesResponseType(typeof(PublisherResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreatePublisherRequest request, CancellationToken ct)
    {
        var value = await publishers.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetByCompanyName), new { companyName = value.CompanyName }, value);
    }

    [HttpPut]
    [Authorize(Policy = DefaultAccessRights.UpdatePublisher)]
    [ProducesResponseType(typeof(PublisherResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update([FromBody] UpdatePublisherRequest request, CancellationToken ct)
    {
        var value = await publishers.UpdateAsync(request, ct);
        return Ok(value);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<PublisherResponse>>> GetAll(CancellationToken ct)
        => Ok(await publishers.GetAllAsync(ct));

    [HttpGet("{companyName}")]
    [AllowAnonymous]
    public async Task<ActionResult<PublisherResponse>> GetByCompanyName(string companyName, CancellationToken ct)
    {
        var publisher = await publishers.GetByCompanyNameAsync(companyName, ct);
        return publisher is null ? NotFound() : Ok(publisher);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.DeletePublisher)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await publishers.DeleteAsync(id, ct);
        return NoContent();
    }

    /// <summary>Games by publisher name.</summary>
    [HttpGet("{companyName}/games")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<GameResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<GameResponse>>> GetGamesByPublisher(string companyName, CancellationToken ct)
    {
        var (notFound, gamesList) = await publishers.GetGamesByPublisherNameAsync(companyName, ct);

        return notFound ? NotFound() : Ok(gamesList);
    }
}
