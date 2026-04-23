using Gamestore.Application.Features.Genres.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IGenreService
{
    Task<GenreResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<GenreResponse>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<GenreResponse>> GetChildrenAsync(Guid parentId, CancellationToken ct = default);

    Task<IReadOnlyList<GenreResponse>> GetByGameKeyAsync(string key, CancellationToken ct = default);

    Task<GenreResponse> CreateAsync(CreateGenreRequest request, CancellationToken ct = default);

    Task<GenreResponse> UpdateAsync(UpdateGenreRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);
}