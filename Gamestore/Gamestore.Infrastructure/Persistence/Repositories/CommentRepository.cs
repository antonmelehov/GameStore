using Gamestore.Application.Abstractions.Persistence.Repositories;
using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence.Repositories;

public sealed class CommentRepository(AppDbContext dbContext) : ICommentRepository
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task AddAsync(Comment comment, CancellationToken ct = default)
    {
        await _dbContext.Comments.AddAsync(comment, ct);
    }

    public Task UpdateAsync(Comment comment, CancellationToken ct = default)
    {
        _dbContext.Comments.Update(comment);
        return Task.CompletedTask;
    }

    public async Task<Comment?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbContext.Comments.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<IReadOnlyList<Comment>> GetByGameIdAsync(Guid gameId, CancellationToken ct = default)
    {
        return await _dbContext.Comments
            .Where(c => c.GameId == gameId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Comment>> GetChildrenByParentIdAsync(Guid parentCommentId, CancellationToken ct = default)
    {
        return await _dbContext.Comments
            .Where(c => c.ParentCommentId == parentCommentId)
            .ToListAsync(ct);
    }

    public Task<long> SoftDeleteQuoteChildrenAsync(Guid parentCommentId, string deletedText, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}