using System.Diagnostics.CodeAnalysis;
using Gamestore.Application.Abstractions.Persistence;
using Gamestore.Application.Abstractions.Persistence.Repositories;

namespace Gamestore.Infrastructure.Persistence;

[SuppressMessage(
    "Major Code Smell",
    "S107:Methods should not have too many parameters",
    Justification = "UnitOfWork aggregates repositories for DI; more than 7 dependencies here is acceptable.")]
public sealed class UnitOfWork(
    AppDbContext db,
    IGameRepository games,
    IGenreRepository genres,
    IPlatformRepository platforms,
    IPublisherRepository publishers,
    IOrderRepository orderRepository,
    ICommentRepository comments,
    IUserBanRepository userBans,
    IAppUserRepository appUsers,
    IUserNotificationMethodRepository userNotificationMethods,
    IRoleRepository roles,
    IUserRoleRepository userRoles,
    IAccessRightRepository accessRights,
    IRoleAccessRightRepository roleAccessRights) : IUnitOfWork // NOSONAR
{
    private readonly AppDbContext _db = db;

    public IGameRepository Games { get; } = games;

    public IGenreRepository Genres { get; } = genres;

    public IPlatformRepository Platforms { get; } = platforms;

    public IPublisherRepository Publishers { get; } = publishers;

    public IOrderRepository Orders { get; } = orderRepository;

    public ICommentRepository Comments { get; } = comments;

    public IUserBanRepository UserBans { get; } = userBans;

    public IAppUserRepository AppUsers { get; } = appUsers;

    public IUserNotificationMethodRepository UserNotificationMethods { get; } = userNotificationMethods;

    public IRoleRepository Roles { get; } = roles;

    public IUserRoleRepository UserRoles { get; } = userRoles;

    public IAccessRightRepository AccessRights { get; } = accessRights;

    public IRoleAccessRightRepository RoleAccessRights => roleAccessRights;

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}