using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Abstractions.Validation;
using Gamestore.Application.Features.Comments.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Comments;

public sealed class CommentService(
    IUnitOfWork unitOfWork,
    ICommentServiceValidator validator,
    ICurrentUser currentUser) : ICommentService
{
    private static readonly string DeletedText = "A comment/quote was deleted";

    private static readonly Dictionary<string, Func<DateTime, DateTime?>> BanDurationMap =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["1 hour"] = now => now.AddHours(1),
            ["1 day"] = now => now.AddDays(1),
            ["1 week"] = now => now.AddDays(7),
            ["1 month"] = now => now.AddMonths(1),
            ["permanent"] = _ => null,
        };

    private static readonly string[] BanDurations = [.. BanDurationMap.Keys];

    private readonly IUnitOfWork _uow = unitOfWork;
    private readonly ICommentServiceValidator _validator = validator;
    private readonly ICurrentUser _currentUser = currentUser;

    public async Task<IReadOnlyList<CommentResponse>> GetByGameKeyAsync(string gameKey, CancellationToken ct = default)
    {
        var gameId = await _validator.GetGameIdByKeyOrThrowAsync(gameKey, ct);

        var comments = await _uow.Comments.GetByGameIdAsync(gameId, ct);

        var tree = BuildCommentTree(comments);

        return tree;
    }

    public Task AddAsync(string gameKey, AddCommentRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Comment is null)
        {
            throw new ArgumentException("Comment is required.", nameof(request));
        }

        return AddInternalAsync(gameKey, request, ct);
    }

    public async Task DeleteAsync(string gameKey, Guid commentId, CancellationToken ct = default)
    {
        var gameId = await _validator.GetGameIdByKeyOrThrowAsync(gameKey, ct);

        await _validator.ValidateCommentBelongsToGameAsync(commentId, gameId, ct);

        var comment = await _uow.Comments.GetByIdAsync(commentId, ct) ?? throw new KeyNotFoundException($"Comment with id {commentId} was not found.");

        if (comment.IsDeleted)
        {
            return;
        }

        MarkCommentAsDeleted(comment);
        await _uow.Comments.UpdateAsync(comment, ct);

        var quotesDeleted = await _uow.Comments.SoftDeleteQuoteChildrenAsync(commentId, DeletedText, ct);

        var delta = -(1L + quotesDeleted);
        await _uow.Games.IncrementActiveCommentsCountAsync(gameId, delta, ct);

        await _uow.SaveChangesAsync(ct);
    }

    public Task<IReadOnlyList<string>> GetBanDurationsAsync(CancellationToken ct = default)
    {
        return Task.FromResult<IReadOnlyList<string>>(BanDurations);
    }

    public async Task BanUserAsync(BanUserRequest request, CancellationToken ct = default)
    {
        var userName = request.User.Trim();
        var duration = request.Duration.Trim();

        var bannedUntil = CalculateBannedUntil(duration);

        var existing = await _uow.UserBans.GetByUserNameAsync(userName, ct);

        if (existing is null)
        {
            var ban = new UserBan
            {
                Id = Guid.NewGuid(),
                UserName = userName,
                BannedUntil = bannedUntil,
            };

            await _uow.UserBans.AddAsync(ban, ct);
        }
        else
        {
            existing.BannedUntil = bannedUntil;
            await _uow.UserBans.UpdateAsync(existing, ct);
        }

        await _uow.SaveChangesAsync(ct);
    }

    private async Task AddInternalAsync(string gameKey, AddCommentRequest request, CancellationToken ct)
    {
        var gameId = await _validator.GetGameIdByKeyOrThrowAsync(gameKey, ct);

        var body = request.Comment!.Body.Trim();
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Comment body is required.", nameof(request));
        }

        var name = _currentUser.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            name = _currentUser.Email.Trim();
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("Authenticated user has no Name/Email claims.");
        }

        await _validator.EnsureUserNotBannedAsync(name, ct);
        await _validator.ValidateParentCommentAsync(request.ParentId, gameId, ct);

        Comment? parent = null;
        var normalizedAction = NormalizeAction(request.Action);

        if (request.ParentId is not null)
        {
            parent = await _uow.Comments.GetByIdAsync(request.ParentId.Value, ct)
                     ?? throw new KeyNotFoundException($"Parent comment with id {request.ParentId} was not found.");
        }

        var comment = new Comment
        {
            Id = Guid.NewGuid(),
            Name = name,
            Body = body,
            GameId = gameId,
            ParentCommentId = request.ParentId,
            IsQuote = false,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
        };

        switch (normalizedAction)
        {
            case "Reply":
                if (parent is not null)
                {
                    comment.Body = $"{parent.Name}, {body}";
                }

                break;

            case "Quote":
                if (parent is not null)
                {
                    var parentBody = parent.IsDeleted ? DeletedText : parent.Body;
                    comment.Body = $"{parentBody}, {body}";
                    comment.IsQuote = true;
                }

                break;
            default:
                break;
        }

        await _uow.Comments.AddAsync(comment, ct);
        await _uow.Games.IncrementActiveCommentsCountAsync(gameId, +1, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private static string? NormalizeAction(string? action)
    {
        if (string.IsNullOrWhiteSpace(action))
        {
            return null;
        }

        var trimmed = action.Trim();

        if (string.Equals(trimmed, "Reply", StringComparison.OrdinalIgnoreCase))
        {
            return "Reply";
        }

        if (string.Equals(trimmed, "Quote", StringComparison.OrdinalIgnoreCase))
        {
            return "Quote";
        }

        return null;
    }

    private static void MarkCommentAsDeleted(Comment comment)
    {
        comment.IsDeleted = true;
        comment.Body = DeletedText;
    }

    private static DateTime? CalculateBannedUntil(string duration)
    {
        if (!BanDurationMap.TryGetValue(duration, out var calculator))
        {
            throw new ArgumentException("Unsupported ban duration.", nameof(duration));
        }

        var now = DateTime.UtcNow;
        return calculator(now);
    }

    private static List<CommentResponse> BuildCommentTree(IReadOnlyList<Comment> comments)
    {
        var map = new Dictionary<Guid, CommentResponse>(comments.Count);

        foreach (var c in comments)
        {
            var body = c.IsDeleted ? DeletedText : c.Body;

            map[c.Id] = new CommentResponse
            {
                Id = c.Id,
                Name = c.Name,
                Body = body,
                ChildComments = [],
            };
        }

        var roots = new List<CommentResponse>();

        foreach (var c in comments)
        {
            var response = map[c.Id];

            if (c.ParentCommentId is null)
            {
                roots.Add(response);
            }
            else if (map.TryGetValue(c.ParentCommentId.Value, out var parent))
            {
                parent.ChildComments.Add(response);
            }
            else
            {
                roots.Add(response);
            }
        }

        return roots;
    }
}
