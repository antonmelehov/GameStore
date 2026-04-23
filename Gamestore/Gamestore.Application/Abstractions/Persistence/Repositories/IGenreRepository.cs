using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IGenreRepository
{
    Task AddAsync(Genre genre, CancellationToken ct = default);

    Task UpdateAsync(Genre genre, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    Task<Genre?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<Genre>> GetByGameKeyAsync(string key, CancellationToken ct = default);

    Task<IReadOnlyList<Genre>> GetChildrenAsync(Guid parentId, CancellationToken ct = default);

    Task<bool> HasGamesAsync(Guid id, CancellationToken ct = default);

    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);

    Task<bool> ExistsByNameOtherAsync(Guid id, string name, CancellationToken ct = default);

    Task<bool> HasChildrenAsync(Guid id, CancellationToken ct = default);

    Task<bool> AllExistAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}