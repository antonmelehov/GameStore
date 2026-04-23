using Gamestore.Application.Features.Comments.Dto;

namespace Gamestore.Application.Abstractions.Services;

public interface ICommentService
{
    Task<IReadOnlyList<CommentResponse>> GetByGameKeyAsync(string gameKey, CancellationToken ct = default);

    Task AddAsync(string gameKey, AddCommentRequest request, CancellationToken ct = default);

    Task DeleteAsync(string gameKey, Guid commentId, CancellationToken ct = default);

    Task<IReadOnlyList<string>> GetBanDurationsAsync(CancellationToken ct = default);

    Task BanUserAsync(BanUserRequest request, CancellationToken ct = default);
}