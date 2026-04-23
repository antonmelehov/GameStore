using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IAccessRightRepository
{
    Task<List<string>> GetPermissionNamesByUserIdAsync(Guid userId, CancellationToken ct = default);

    Task<List<string>> GetAllNamesAsync(CancellationToken ct = default);

    Task<List<AccessRight>> GetByNamesAsync(List<string> names, CancellationToken ct = default);

    Task<List<Guid>> GetIdsByNamesAsync(List<string> names, CancellationToken ct = default);

    Task<bool> HasAccessRightAsync(Guid userId, string accessRightName, CancellationToken ct = default);
}