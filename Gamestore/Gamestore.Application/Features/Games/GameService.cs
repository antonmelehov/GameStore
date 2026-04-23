using System.Text;
using System.Text.Json;
using AutoMapper;
using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Images;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Storage;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Common.Collections;
using Gamestore.Application.Common.Slug;
using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Games.Filtering;
using Gamestore.Application.Features.Games.Options;
using Gamestore.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Gamestore.Application.Features.Games;

public sealed class GameService(
    IUnitOfWork uow,
    IMapper mapper,
    IGameServiceValidator validator,
    ICurrentUser currentUser,
    IDataUriImageDecoder imageDecoder,
    IGameImageStorage imageStorage,
    ILogger<GameService> logger) : IGameService
{
    private readonly IUnitOfWork _uow = uow;
    private readonly IMapper _mapper = mapper;
    private readonly IGameServiceValidator _validator = validator;
    private readonly ICurrentUser _currentUser = currentUser;
    private readonly IDataUriImageDecoder _imageDecoder = imageDecoder;
    private readonly IGameImageStorage _imageStorage = imageStorage;
    private readonly ILogger<GameService> _logger = logger;
    private static readonly JsonSerializerOptions JsonOpts = new() { WriteIndented = true };

    public async Task<GameResponse?> GetByKeyAsync(string key, CancellationToken ct = default)
    {
        var entity = await _uow.Games.GetByKeyAsync(key, ct);

        if (entity is null)
        {
            return null;
        }

        entity.ViewCount++;

        await _uow.Games.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<GameResponse>(entity);
    }

    public async Task<GameResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _uow.Games.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.Map<GameResponse>(entity);
    }

    public async Task<IReadOnlyList<GameResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _uow.Games.GetAllAsync(ct);
        return [.. list.Select(_mapper.Map<GameResponse>)];
    }

    public async Task<IReadOnlyList<GameResponse>> GetAllWithoutFiltersAsync(CancellationToken ct = default)
    {
        var list = await _uow.Games.GetAllIncludingDeletedAsync(ct);
        return [.. list.Select(_mapper.Map<GameResponse>)];
    }

    public Task<GamesPageResponse> GetFilteredAsync(GetGamesQuery query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return GetFilteredInternalAsync(query, ct);
    }

    public async Task<IReadOnlyList<GameResponse>> GetByGenreIdAsync(Guid genreId, CancellationToken ct = default)
    {
        var list = await _uow.Games.GetByGenreIdAsync(genreId, ct);
        return [.. list.Select(_mapper.Map<GameResponse>)];
    }

    public async Task<IReadOnlyList<GameResponse>> GetByPlatformIdAsync(Guid platformId, CancellationToken ct = default)
    {
        var list = await _uow.Games.GetByPlatformIdAsync(platformId, ct);
        return [.. list.Select(_mapper.Map<GameResponse>)];
    }

    public async Task<FileDownload?> GetFileAsync(string key, CancellationToken ct = default)
    {
        var entity = await _uow.Games.GetByKeyAsync(key, ct);
        if (entity is null)
        {
            return null;
        }

        var dto = _mapper.Map<GameResponse>(entity);
        var json = JsonSerializer.Serialize(dto, JsonOpts);

        return new FileDownload
        {
            FileName = $"_{dto.Key}.txt",
            Content = Encoding.UTF8.GetBytes(json),
        };
    }

    public async Task DeleteByKeyAsync(string key, CancellationToken ct = default)
    {
        await _validator.ValidateGameKeyExistsAsync(key, ct);

        var entity = await _uow.Games.GetByKeyAsync(key, ct);
        if (entity is not null && !string.IsNullOrWhiteSpace(entity.ImageBlobName))
        {
            await _imageStorage.DeleteAsync(entity.ImageBlobName!, ct);

            entity.ImageBlobName = null;
            entity.ImageContentType = null;

            await _uow.Games.UpdateAsync(entity, ct);
        }

        await _uow.Games.DeleteByKeyAsync(key, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<GameResponse> CreateAsync(CreateGameRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateCreateGameRequestParametersAsync(request, ct);

        var name = request.Game.Name.Trim();
        var decidedKey = string.IsNullOrWhiteSpace(request.Game.Key) ? SlugGenerator.From(name) : request.Game.Key!.Trim();

        await _validator.ValidateGameKeyIsUniqueAsync(decidedKey, id: null, ct);

        var id = Guid.NewGuid();
        var genreIds = request.Genres.Distinct().ToList();
        var platformIds = request.Platforms.Distinct().ToList();

        var entity = new Game
        {
            Id = id,
            Name = name,
            Key = decidedKey,
            Description = string.IsNullOrWhiteSpace(request.Game.Description) ? null : request.Game.Description.Trim(),

            Price = (decimal)request.Game.Price,
            UnitInStock = request.Game.UnitInStock,
            Discount = request.Game.Discount,
            PublisherId = request.Publisher,

            GameGenres = [],
            GamePlatforms = [],
        };

        foreach (var gid in genreIds)
        {
            entity.GameGenres.Add(new GameGenre { GameId = id, GenreId = gid });
        }

        foreach (var pid in platformIds)
        {
            entity.GamePlatforms.Add(new GamePlatform { GameId = id, PlatformId = pid });
        }

        string? uploadedBlobName = null;
        try
        {
            if (!string.IsNullOrWhiteSpace(request.Image))
            {
                var (blobName, contentType) = await UploadImageFromRequestAsync(entity.Key, request.Image!, ct);
                uploadedBlobName = blobName;

                entity.ImageBlobName = blobName;
                entity.ImageContentType = contentType;
            }

            await _uow.Games.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
        }
        catch
        {
            if (!string.IsNullOrWhiteSpace(uploadedBlobName))
            {
                await _imageStorage.DeleteAsync(uploadedBlobName!, ct);
            }

            throw;
        }

        return _mapper.Map<GameResponse>(entity);
    }

    public async Task<GameResponse> UpdateAsync(UpdateGameRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateUpdateGameRequestParametersAsync(request, ct);

        var entity = await _uow.Games.GetAggregateForUpdateIncludingDeletedAsync(request.Game.Id, ct) ?? throw new KeyNotFoundException($"Game with provided id does not exist. Id: {request.Game.Id}");

        if (entity.IsDeleted && !_currentUser.HasPermission(DefaultAccessRights.EditDeletedGame))
        {
            throw new InvalidOperationException("Cannot edit a deleted game.");
        }

        var newName = request.Game.Name.Trim();
        var candidateKey = request.Game.Key?.Trim();

        var decidedKey = GameKeyPolicy.DecideNewKey(entity.Name, entity.Key, newName, candidateKey);

        if (decidedKey is not null && !string.Equals(decidedKey, entity.Key, StringComparison.Ordinal))
        {
            await _validator.ValidateGameKeyIsUniqueAsync(decidedKey, entity.Id, ct);
            entity.Key = decidedKey;
        }

        entity.Name = newName;

        entity.Description = string.IsNullOrWhiteSpace(request.Game.Description)
            ? null
            : request.Game.Description.Trim();

        entity.Price = (decimal)request.Game.Price;
        entity.UnitInStock = request.Game.UnitInStock;
        entity.Discount = request.Game.Discount;
        entity.PublisherId = request.Publisher;

        var genreIds = request.Genres.Distinct().ToList();
        var platformIds = request.Platforms.Distinct().ToList();

        var newGenreIdsSet = genreIds.ToHashSet();
        var newPlatformIdsSet = platformIds.ToHashSet();

        entity.GameGenres.RemoveWhere(g => !newGenreIdsSet.Contains(g.GenreId));
        entity.GamePlatforms.RemoveWhere(p => !newPlatformIdsSet.Contains(p.PlatformId));

        foreach (var gid in newGenreIdsSet)
        {
            if (!entity.GameGenres.Any(g => g.GenreId == gid))
            {
                entity.GameGenres.Add(new GameGenre { GameId = entity.Id, GenreId = gid });
            }
        }

        foreach (var pid in newPlatformIdsSet)
        {
            if (!entity.GamePlatforms.Any(p => p.PlatformId == pid))
            {
                entity.GamePlatforms.Add(new GamePlatform { GameId = entity.Id, PlatformId = pid });
            }
        }

        var oldBlobName = entity.ImageBlobName;
        string? newBlobName = null;

        if (!string.IsNullOrWhiteSpace(request.Image))
        {
            var (blobName, contentType) = await UploadImageFromRequestAsync(entity.Key, request.Image!, ct);
            newBlobName = blobName;

            entity.ImageBlobName = blobName;
            entity.ImageContentType = contentType;
        }

        try
        {
            await _uow.Games.UpdateAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
        }
        catch
        {
            if (!string.IsNullOrWhiteSpace(newBlobName))
            {
                await _imageStorage.DeleteAsync(newBlobName!, ct);
            }

            throw;
        }

        if (!string.IsNullOrWhiteSpace(newBlobName) && !string.IsNullOrWhiteSpace(oldBlobName))
        {
            try
            {
                await _imageStorage.DeleteAsync(oldBlobName!, ct);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to delete old game image blob after update. GameId={GameId}, GameKey={GameKey}, OldBlobName={OldBlobName}, NewBlobName={NewBlobName}",
                    entity.Id,
                    entity.Key,
                    oldBlobName,
                    newBlobName);
            }
        }

        return _mapper.Map<GameResponse>(entity);
    }

    private async Task<(string BlobName, string ContentType)> UploadImageFromRequestAsync(
        string gameKey,
        string imageDataUri,
        CancellationToken ct)
    {
        var decoded = _imageDecoder.Decode(imageDataUri);
        var uploaded = await _imageStorage.UploadAsync(gameKey, decoded.Bytes, decoded.ContentType, ct);

        return (uploaded.BlobName, decoded.ContentType);
    }

    private static int ResolvePageSize(string? pageSizeText, int totalCount)
    {
        if (string.IsNullOrWhiteSpace(pageSizeText))
        {
            return 10;
        }

        var normalized = pageSizeText.Trim();

        if (normalized.Equals(GamePaginationOptions.All, StringComparison.OrdinalIgnoreCase))
        {
            return totalCount;
        }

        return normalized switch
        {
            GamePaginationOptions.Ten => 10,
            GamePaginationOptions.Twenty => 20,
            GamePaginationOptions.Fifty => 50,
            GamePaginationOptions.Hundred => 100,
            _ => 10,
        };
    }

    private static List<IGameQueryStep<Game>> BuildPipeline(GetGamesQuery query)
    {
        var steps = new List<IGameQueryStep<Game>>
        {
            new GenreFilterStep(query.Genres),
            new PlatformFilterStep(query.Platforms),
            new PublisherFilterStep(query.Publishers),
            new PriceFilterStep(query.MinPrice, query.MaxPrice),
            new PublishDateFilterStep(query.PublishDate),
            new NameFilterStep(query.Name),
            new SortingStep(query.SortBy),
            new PaginationStep(query.Page, query.PageSize),
        };

        return steps;
    }

    private async Task<GamesPageResponse> GetFilteredInternalAsync(GetGamesQuery query, CancellationToken ct = default)
    {
        var steps = BuildPipeline(query);

        var result = await _uow.Games.GetByPipelineAsync(steps, ct);

        var totalCount = result.TotalCount;
        var pageSize = ResolvePageSize(query.PageSize, totalCount);

        int totalPages = 0;

        if (totalCount > 0 && pageSize > 0)
        {
            totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        }
        else if (totalCount > 0)
        {
            totalPages = 1;
        }

        var currentPage = query.Page <= 0 ? 1 : query.Page;

        var games = result.Items.Select(_mapper.Map<GameResponse>).ToList();

        return new GamesPageResponse
        {
            Games = games,
            TotalPages = totalPages,
            CurrentPage = currentPage,
        };
    }
}
