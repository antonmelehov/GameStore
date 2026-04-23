using Gamestore.Domain.Entities;

namespace Gamestore.Application.Abstractions.Persistence.Repositories;

public interface ICommentRepository
{
    Task AddAsync(Comment comment, CancellationToken ct = default);

    Task UpdateAsync(Comment comment, CancellationToken ct = default);

    Task<Comment?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<Comment>> GetByGameIdAsync(Guid gameId, CancellationToken ct = default);

    Task<IReadOnlyList<Comment>> GetChildrenByParentIdAsync(Guid parentCommentId, CancellationToken ct = default);

    Task<long> SoftDeleteQuoteChildrenAsync(Guid parentCommentId, string deletedText, CancellationToken ct = default);
}