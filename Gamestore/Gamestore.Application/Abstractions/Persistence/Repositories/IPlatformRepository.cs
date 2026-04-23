using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IPlatformRepository
{
    Task AddAsync(Platform platform, CancellationToken ct = default);

    Task UpdateAsync(Platform platform, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<Platform?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Platform>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<Platform>> GetByGameKeyAsync(string key, CancellationToken ct = default);

    Task<bool> ExistsByTypeAsync(string type, CancellationToken ct);

    Task<bool> ExistsByTypeOtherAsync(Guid id, string type, CancellationToken ct);

    Task<bool> HasGamesAsync(Guid id, CancellationToken ct);

    Task<bool> AllExistAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}