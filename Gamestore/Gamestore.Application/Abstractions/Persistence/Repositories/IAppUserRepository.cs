using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IAppUserRepository
{
    Task<List<AppUser>> GetAllActiveAsync(CancellationToken ct = default);

    Task<AppUser?> GetActiveByIdAsync(Guid id, CancellationToken ct = default);

    Task<List<AppUser>> GetActiveByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default);

    Task<AppUser?> FindByEmailAsync(string email, CancellationToken ct = default);

    Task AddAsync(AppUser user, CancellationToken ct = default);
}