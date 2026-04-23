using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories;

public sealed class UserBanRepository(AppDbContext dbContext) : IUserBanRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<UserBan?> GetByUserNameAsync(string userName, CancellationToken ct = default)
    {
        return await _dbContext.UserBans.FirstOrDefaultAsync(b => b.UserName == userName, ct);
    }

    public async Task AddAsync(UserBan ban, CancellationToken ct = default)
    {
        await _dbContext.UserBans.AddAsync(ban, ct);
    }

    public Task UpdateAsync(UserBan ban, CancellationToken ct = default)
    {
        _dbContext.UserBans.Update(ban);
        return Task.CompletedTask;
    }
}