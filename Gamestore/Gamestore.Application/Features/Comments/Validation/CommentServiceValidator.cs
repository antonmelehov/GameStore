using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Validation;

namespace Gamestore.Application.Features.Comments.Validation;

public sealed class CommentServiceValidator(IUnitOfWork unitOfWork) : ServicesValidator(unitOfWork), ICommentServiceValidator
{
    private const string GameNotExistErrorMessage = "Game with provided key does not exist.";
    private const string ParentCommentNotExistErrorMessage = "Parent comment with provided id does not exist.";
    private const string CommentNotExistErrorMessage = "Comment with provided id does not exist.";

    private readonly IUnitOfWork _uow = unitOfWork;

    public async Task<Guid> GetGameIdByKeyOrThrowAsync(string gameKey, CancellationToken ct = default)
    {
        var game = await _uow.Games.GetByKeyAsync(gameKey, ct) ?? throw new KeyNotFoundException($"{GameNotExistErrorMessage} Key: {gameKey}");

        return game.Id;
    }

    public async Task EnsureUserNotBannedAsync(string userName, CancellationToken ct = default)
    {
        var name = userName.Trim();

        var ban = await _uow.UserBans.GetByUserNameAsync(name, ct);

        if (ban is null)
        {
            return;
        }

        var now = DateTime.UtcNow;

        if (ban.BannedUntil is null || ban.BannedUntil > now)
        {
            throw new InvalidOperationException($"User '{name}' is banned from commenting.");
        }
    }

    public async Task ValidateParentCommentAsync(Guid? parentId, Guid gameId, CancellationToken ct = default)
    {
        if (parentId is null)
        {
            return;
        }

        var parent = await _uow.Comments.GetByIdAsync(parentId.Value, ct) ?? throw new KeyNotFoundException($"{ParentCommentNotExistErrorMessage} Id: {parentId}");

        if (parent.GameId != gameId)
        {
            throw new ArgumentException("Parent comment does not belong to the specified game.", nameof(parentId));
        }
    }

    public async Task ValidateCommentBelongsToGameAsync(Guid commentId, Guid gameId, CancellationToken ct = default)
    {
        var comment = await _uow.Comments.GetByIdAsync(commentId, ct) ?? throw new KeyNotFoundException($"{CommentNotExistErrorMessage} Id: {commentId}");

        if (comment.GameId != gameId)
        {
            throw new ArgumentException("Comment does not belong to the specified game.", nameof(commentId));
        }
    }
}