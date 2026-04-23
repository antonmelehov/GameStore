using Gamestore.Application.Features.Games.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IGameService
{
    Task<GameResponse?> GetByKeyAsync(string key, CancellationToken ct = default);

    Task<GameResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<GameResponse>> GetAllAsync(CancellationToken ct = default);

    Task<GamesPageResponse> GetFilteredAsync(GetGamesQuery query, CancellationToken ct = default);

    Task<IReadOnlyList<GameResponse>> GetByGenreIdAsync(Guid genreId, CancellationToken ct = default);

    Task<IReadOnlyList<GameResponse>> GetByPlatformIdAsync(Guid platformId, CancellationToken ct = default);

    Task<FileDownload?> GetFileAsync(string key, CancellationToken ct = default);

    Task<GameResponse> CreateAsync(CreateGameRequest request, CancellationToken ct = default);

    Task<GameResponse> UpdateAsync(UpdateGameRequest request, CancellationToken ct = default);

    Task DeleteByKeyAsync(string key, CancellationToken ct = default);

    Task<IReadOnlyList<GameResponse>> GetAllWithoutFiltersAsync(CancellationToken ct = default);
}