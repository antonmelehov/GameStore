using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface IUserBanRepository
{
    Task<UserBan?> GetByUserNameAsync(string userName, CancellationToken ct = default);

    Task AddAsync(UserBan ban, CancellationToken ct = default);

    Task UpdateAsync(UserBan ban, CancellationToken ct = default);
}