using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories;

public sealed class PublisherRepository(AppDbContext db) : IPublisherRepository
{
    public Task AddAsync(Publisher publisher, CancellationToken ct = default) =>
        db.Publishers.AddAsync(publisher, ct).AsTask();

    public Task UpdateAsync(Publisher publisher, CancellationToken ct = default)
    {
        db.Publishers.Update(publisher);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        db.Publishers.Remove(new Publisher { Id = id });
        return Task.CompletedTask;
    }

    public Task<Publisher?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Publishers
          .AsNoTracking()
          .FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Publisher?> GetByCompanyNameAsync(string companyName, CancellationToken ct = default) =>
        db.Publishers
          .AsNoTracking()
          .FirstOrDefaultAsync(p => p.CompanyName == companyName, ct);

    public async Task<IReadOnlyList<Publisher>> GetAllAsync(CancellationToken ct = default) =>
        await db.Publishers
                .AsNoTracking()
                .OrderBy(p => p.CompanyName)
                .ToListAsync(ct);

    public Task<Publisher?> GetByGameKeyAsync(string key, CancellationToken ct = default) =>
        db.Publishers
          .AsNoTracking()
          .Where(p => p.Games.Any(g => g.Key == key))
          .FirstOrDefaultAsync(ct);

    public Task<bool> ExistsByCompanyNameAsync(string companyName, CancellationToken ct = default) =>
        db.Publishers.AnyAsync(p => p.CompanyName == companyName, ct);

    public Task<bool> ExistsByCompanyNameOtherAsync(Guid id, string companyName, CancellationToken ct = default) =>
        db.Publishers.AnyAsync(p => p.Id != id && p.CompanyName == companyName, ct);

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Publishers.AnyAsync(p => p.Id == id, ct);

    public Task<bool> HasGamesAsync(Guid id, CancellationToken ct = default) =>
        db.Games.AnyAsync(g => g.PublisherId == id, ct);
}
