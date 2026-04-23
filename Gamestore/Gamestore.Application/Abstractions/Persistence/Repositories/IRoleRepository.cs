using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IRoleRepository
{
    Task<List<Role>> GetAllAsync(CancellationToken ct = default);

    Task<Role?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<Guid?> FindIdByNameAsync(string name, CancellationToken ct = default);

    Task<List<Role>> GetByIdsAsync(List<Guid> ids, CancellationToken ct = default);

    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);

    Task<bool> ExistsByNameOtherAsync(Guid id, string name, CancellationToken ct = default);

    Task<bool> HasUsersAsync(Guid roleId, CancellationToken ct = default);

    Task AddAsync(Role role, CancellationToken ct = default);

    Task UpdateAsync(Role role, CancellationToken ct = default);

    Task DeleteAsync(Role role, CancellationToken ct = default);
}