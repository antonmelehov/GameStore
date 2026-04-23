using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Storage;
using Gamestore.Application.Features.Comments.Dto;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Genres.Dto;
using Gamestore.Application.Features.Platforms.Dto;
using Gamestore.Application.Features.Publishers.Dto;
using Gamestore.Domain.Entities;
using Gamestore.WebApi.Infrastructure.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gamestore.WebApi.Controllers;

[ApiController]
[Route("api/games")]
[Authorize]
public sealed class GamesController(
    IGameService games,
    IGenreService genres,
    IPlatformService platforms,
    IPublisherService publishers,
    IOrderService orders,
    ICommentService commentService,
    IGameOptionsService optionsService,
    IUnitOfWork uow,
    IGameImageStorage imageStorage) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = DefaultAccessRights.AddGame)]
    [ProducesResponseType(typeof(GameResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GameResponse>> Create([FromBody] CreateGameRequest request, CancellationToken ct)
    {
        var created = await games.CreateAsync(request, ct);

        return CreatedAtAction(nameof(GetByKey), new { key = created.Key }, created);
    }

    [HttpPut]
    [Authorize(Policy = DefaultAccessRights.UpdateGame)]
    [ProducesResponseType(typeof(GameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<GameResponse>> Update([FromBody] UpdateGameRequest request, CancellationToken ct)
    {
        var updated = await games.UpdateAsync(request, ct);
        return Ok(updated);
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(GamesPageResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GamesPageResponse>> GetAll([FromQuery] GetGamesQuery query, CancellationToken ct)
        => Ok(await games.GetFilteredAsync(query, ct));

    [HttpGet("{key}")]
    [AllowAnonymous]
    public async Task<ActionResult<GameResponse>> GetByKey(string key, CancellationToken ct)
    {
        var game = await games.GetByKeyAsync(key, ct);
        return game is null ? NotFound() : Ok(game);
    }

    [HttpGet("find/{id:guid}")]
    [AllowAnonymous]
    [ResponseCache(Duration = 60)]
    public async Task<ActionResult<GameResponse>> GetById(Guid id, CancellationToken ct)
    {
        var game = await games.GetByIdAsync(id, ct);
        return game is null ? NotFound() : Ok(game);
    }

    [HttpGet("{key}/file")]
    public async Task<IActionResult> DownloadFile(string key, CancellationToken ct)
    {
        var file = await games.GetFileAsync(key, ct);
        return file is null ? NotFound() : File(file.Content, "text/plain", file.FileName);
    }

    [HttpDelete("{key}")]
    [Authorize(Policy = DefaultAccessRights.DeleteGame)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteByKey(string key, CancellationToken ct)
    {
        await games.DeleteByKeyAsync(key, ct);
        return NoContent();
    }

    /// <summary>Genres by game key.</summary>
    [HttpGet("{key}/genres")]
    [ResponseCache(Duration = 60)]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<GenreResponse>>> GetGenresByGameKey(string key, CancellationToken ct)
        => Ok(await genres.GetByGameKeyAsync(key, ct));

    /// <summary>Platforms by game key.</summary>
    [HttpGet("{key}/platforms")]
    [ResponseCache(Duration = 60)]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<PlatformResponse>>> GetPlatformsByGameKey(string key, CancellationToken ct)
        => Ok(await platforms.GetByGameKeyAsync(key, ct));

    /// <summary>Publisher by game key.</summary>
    [HttpGet("{key}/publisher")]
    [AllowAnonymous]
    public async Task<ActionResult<PublisherResponse>> GetPublisherByGameKey(string key, CancellationToken ct)
    {
        var publisher = await publishers.GetByGameKeyAsync(key, ct);
        return publisher is null ? NotFound() : Ok(publisher);
    }

    [HttpPost("{key}/buy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Buy(string key, CancellationToken ct)
    {
        await orders.AddGameToCartAsync(key, ct);
        return NoContent();
    }

    [HttpGet("{key}/comments")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<CommentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CommentResponse>>> GetComments(string key, CancellationToken ct)
    {
        var comments = await commentService.GetByGameKeyAsync(key, ct);
        return Ok(comments);
    }

    [HttpPost("{key}/comments")]
    [Authorize(Policy = DefaultAccessRights.AddComment)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddComment(string key, [FromBody] AddCommentRequest request, CancellationToken ct)
    {
        await commentService.AddAsync(key, request, ct);
        return NoContent();
    }

    [HttpDelete("{key}/comments/{id:guid}")]
    [Authorize(Policy = DefaultAccessRights.DeleteComment)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteComment(string key, Guid id, CancellationToken ct)
    {
        await commentService.DeleteAsync(key, id, ct);
        return NoContent();
    }

    [HttpGet("pagination-options")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<string>> GetPaginationOptions()
    {
        var options = optionsService.GetPaginationOptions();
        return Ok(options);
    }

    [HttpGet("sorting-options")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<string>> GetSortingOptions()
    {
        var options = optionsService.GetSortingOptions();
        return Ok(options);
    }

    [HttpGet("publish-date-options")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<string>> GetPublishDateOptions()
    {
        var options = optionsService.GetPublishDateOptions();
        return Ok(options);
    }

    [HttpGet("all")]
    [Authorize(Policy = DefaultAccessRights.ViewDeletedGames)]
    [ProducesResponseType(typeof(IReadOnlyList<GameResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GameResponse>>> GetAllNoFilters(CancellationToken ct)
        => Ok(await games.GetAllWithoutFiltersAsync(ct));

    [HttpGet("{key}/image")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGameImage(string key, CancellationToken ct)
    {
        var game = await uow.Games.GetByKeyAsync(key, ct);
        if (game is null || game.IsDeleted || string.IsNullOrWhiteSpace(game.ImageBlobName))
        {
            return NotFound();
        }

        var meta = await imageStorage.GetMetadataAsync(game.ImageBlobName!, ct);
        if (meta is null)
        {
            return NotFound();
        }

        var notModified = HttpCacheHelper.TryHandleConditionalGet(
            Request,
            Response,
            meta.ETag,
            meta.LastModified,
            maxAge: TimeSpan.FromDays(1));

        if (notModified)
        {
            return StatusCode(StatusCodes.Status304NotModified);
        }

        var image = await imageStorage.GetAsync(game.ImageBlobName!, ct);
        if (image is null)
        {
            return NotFound();
        }

        return File(image.Content, image.ContentType);
    }
}