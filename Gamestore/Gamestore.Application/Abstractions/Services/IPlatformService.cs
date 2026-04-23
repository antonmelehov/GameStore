using Gamestore.Application.Features.Platforms.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IPlatformService
{
    Task<PlatformResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<PlatformResponse>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<PlatformResponse>> GetByGameKeyAsync(string key, CancellationToken ct = default);

    Task<PlatformResponse> CreateAsync(CreatePlatformRequest request, CancellationToken ct = default);

    Task<PlatformResponse> UpdateAsync(UpdatePlatformRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);
}