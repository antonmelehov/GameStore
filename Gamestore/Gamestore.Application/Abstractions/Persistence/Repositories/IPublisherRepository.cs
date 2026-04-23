using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IPublisherRepository
{
    Task AddAsync(Publisher publisher, CancellationToken ct = default);

    Task UpdateAsync(Publisher publisher, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<Publisher?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<Publisher?> GetByCompanyNameAsync(string companyName, CancellationToken ct = default);

    Task<IReadOnlyList<Publisher>> GetAllAsync(CancellationToken ct = default);

    Task<Publisher?> GetByGameKeyAsync(string key, CancellationToken ct = default);

    Task<bool> ExistsByCompanyNameAsync(string companyName, CancellationToken ct = default);

    Task<bool> ExistsByCompanyNameOtherAsync(Guid id, string companyName, CancellationToken ct = default);

    Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> HasGamesAsync(Guid id, CancellationToken ct = default);
}