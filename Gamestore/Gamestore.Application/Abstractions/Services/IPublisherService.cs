using Gamestore.Application.Features.Games.Dto;
using Gamestore.Application.Features.Publishers.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface IPublisherService
{
    Task<PublisherResponse> CreateAsync(CreatePublisherRequest request, CancellationToken ct = default);

    Task<PublisherResponse> UpdateAsync(UpdatePublisherRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<PublisherResponse?> GetByCompanyNameAsync(string companyName, CancellationToken ct = default);

    Task<IReadOnlyList<PublisherResponse>> GetAllAsync(CancellationToken ct = default);

    Task<PublisherResponse?> GetByGameKeyAsync(string gameKey, CancellationToken ct = default);

    Task<(bool NotFound, IReadOnlyList<GameResponse> Games)> GetGamesByPublisherNameAsync(string companyName, CancellationToken ct = default);
}