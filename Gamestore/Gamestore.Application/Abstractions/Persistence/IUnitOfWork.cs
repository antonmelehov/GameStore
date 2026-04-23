using Gamestore.Application.Abstractions.Persistence.Repositories;

namespace Gamestore.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    IGameRepository Games { get; }

    IGenreRepository Genres { get; }

    IPlatformRepository Platforms { get; }

    IPublisherRepository Publishers { get; }

    IOrderRepository Orders { get; }

    ICommentRepository Comments { get; }

    IUserBanRepository UserBans { get; }

    IAppUserRepository AppUsers { get; }

    IUserNotificationMethodRepository UserNotificationMethods { get; }

    IRoleRepository Roles { get; }

    IUserRoleRepository UserRoles { get; }

    IAccessRightRepository AccessRights { get; }

    IRoleAccessRightRepository RoleAccessRights { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}