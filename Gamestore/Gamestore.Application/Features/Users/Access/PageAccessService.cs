using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Services;
using Gamestore.Application.Features.Users.Dto;
using Gamestore.Domain.Entities;

namespace Gamestore.Application.Features.Users.Access;

public sealed class PageAccessService(IUnitOfWork uow) : IPageAccessService
{
    private readonly IUnitOfWork _uow = uow;

    private static readonly List<string> GuestRights =
    [
        DefaultAccessRights.ViewGame,
    ];

    private static readonly Dictionary<string, List<string>> Map =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Genre"] =
            [
                DefaultAccessRights.CreateGenre,
                DefaultAccessRights.UpdateGenre,
                DefaultAccessRights.DeleteGenre,
            ],
            ["Platform"] =
            [
                DefaultAccessRights.CreatePlatform,
                DefaultAccessRights.UpdatePlatform,
                DefaultAccessRights.DeletePlatform,
            ],
            ["Publisher"] =
            [
                DefaultAccessRights.CreatePublisher,
                DefaultAccessRights.UpdatePublisher,
                DefaultAccessRights.DeletePublisher,
            ],

            ["Orders"] =
            [
                DefaultAccessRights.ViewOrders,
            ],

            ["Users"] =
            [
                DefaultAccessRights.CreateUser,
                DefaultAccessRights.UpdateUser,
                DefaultAccessRights.DeleteUser,
            ],
            ["Roles"] =
            [
                DefaultAccessRights.CreateRole,
                DefaultAccessRights.UpdateRole,
                DefaultAccessRights.DeleteRole,
            ],

            ["Games"] =
            [
                DefaultAccessRights.AddGame,
                DefaultAccessRights.UpdateGame,
                DefaultAccessRights.DeleteGame,
                DefaultAccessRights.EditDeletedGame,
            ],
        };

    public Task<UserAccessResponse> CheckAsync(
        UserAccessRequest request,
        Guid? userId,
        CancellationToken ct = default)
    {
        var prepared = Prepare(request, userId);

        if (prepared.IsGuest)
        {
            var ok = prepared.RequiredAny.Any(r => GuestRights.Contains(r, StringComparer.Ordinal));
            return Task.FromResult(new UserAccessResponse { HasAccess = ok });
        }

        return CheckAuthenticatedAsync(prepared.UserId!.Value, prepared.RequiredAny, ct);
    }

    private async Task<UserAccessResponse> CheckAuthenticatedAsync(
        Guid userId,
        List<string> requiredAny,
        CancellationToken ct)
    {
        foreach (var right in requiredAny)
        {
            if (await _uow.AccessRights.HasAccessRightAsync(userId, right, ct))
            {
                return new UserAccessResponse { HasAccess = true };
            }
        }

        return new UserAccessResponse { HasAccess = false };
    }

    private static PreparedAccessCheck Prepare(UserAccessRequest request, Guid? userId)
    {
        ArgumentNullException.ThrowIfNull(request);

        var page = (request.TargetPage ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(page))
        {
            throw new ArgumentException("targetPage is required.", nameof(request));
        }

        if (!Map.TryGetValue(page, out var requiredAny) || requiredAny.Count == 0)
        {
            throw new ArgumentException($"Unknown targetPage '{page}'.", nameof(request));
        }

        var isGuest = userId is null || userId == Guid.Empty;

        return new PreparedAccessCheck
        {
            UserId = isGuest ? null : userId,
            IsGuest = isGuest,
            RequiredAny = requiredAny,
        };
    }

    private sealed class PreparedAccessCheck
    {
        public Guid? UserId { get; init; }

        public bool IsGuest { get; init; }

        public required List<string> RequiredAny { get; init; }
    }
}
