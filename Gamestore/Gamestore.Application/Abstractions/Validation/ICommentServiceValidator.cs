namespace Gamestore.Application.Abstractions.Validation;

public interface ICommentServiceValidator : IServicesValidator
{
    Task<Guid> GetGameIdByKeyOrThrowAsync(string gameKey, CancellationToken ct = default);

    Task EnsureUserNotBannedAsync(string userName, CancellationToken ct = default);

    Task ValidateParentCommentAsync(Guid? parentId, Guid gameId, CancellationToken ct = default);

    Task ValidateCommentBelongsToGameAsync(Guid commentId, Guid gameId, CancellationToken ct = default);
}