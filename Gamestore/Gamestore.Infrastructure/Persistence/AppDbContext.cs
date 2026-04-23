using Gamestore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gamestore.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();

    public DbSet<Genre> Genres => Set<Genre>();

    public DbSet<Platform> Platforms => Set<Platform>();

    public DbSet<GameGenre> GameGenres => Set<GameGenre>();

    public DbSet<GamePlatform> GamePlatforms => Set<GamePlatform>();

    public DbSet<Publisher> Publishers => Set<Publisher>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderGame> OrderGames => Set<OrderGame>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<UserBan> UserBans => Set<UserBan>();

    public DbSet<AppUser> AppUsers => Set<AppUser>();

    public DbSet<UserNotificationMethod> UserNotificationMethods => Set<UserNotificationMethod>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<AccessRight> AccessRights => Set<AccessRight>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<RoleAccessRight> RoleAccessRights => Set<RoleAccessRight>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired();
            e.Property(x => x.Key).IsRequired();
            e.HasIndex(x => x.Key).IsUnique();
            e.Property(x => x.Price).IsRequired().HasColumnType("decimal(18,2)");
            e.Property(x => x.UnitInStock).IsRequired();
            e.Property(x => x.Discount).IsRequired();
            e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            e.Property(x => x.ViewCount).IsRequired().HasDefaultValue(0);
            e.Property(x => x.ActiveCommentsCount).IsRequired().HasDefaultValue(0);
            e.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);
            e.Property(x => x.DeletedAt).IsRequired(false);
            e.Property(x => x.ImageBlobName).IsRequired(false);
            e.Property(x => x.ImageContentType).IsRequired(false);
        });

        modelBuilder.Entity<Genre>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();

            e.HasOne(x => x.ParentGenre)
             .WithMany(x => x.Children)
             .HasForeignKey(x => x.ParentGenreId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Platform>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Type).IsRequired();
            e.HasIndex(x => x.Type).IsUnique();
        });

        modelBuilder.Entity<GameGenre>(e =>
        {
            e.HasKey(x => new { x.GameId, x.GenreId });
            e.HasOne(x => x.Game)
             .WithMany(g => g.GameGenres)
             .HasForeignKey(x => x.GameId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Genre)
             .WithMany(g => g.GameGenres)
             .HasForeignKey(x => x.GenreId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GamePlatform>(e =>
        {
            e.HasKey(x => new { x.GameId, x.PlatformId });
            e.HasOne(x => x.Game)
             .WithMany(g => g.GamePlatforms)
             .HasForeignKey(x => x.GameId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Platform)
             .WithMany(p => p.GamePlatforms)
             .HasForeignKey(x => x.PlatformId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Publisher>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.CompanyName).IsRequired();
            e.HasIndex(x => x.CompanyName).IsUnique();

            e.Property(x => x.HomePage);
            e.Property(x => x.Description);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.CustomerId).IsRequired();
            e.Property(x => x.Status).IsRequired();
            e.Property(x => x.Date).IsRequired(false);
        });

        modelBuilder.Entity<OrderGame>(e =>
        {
            e.HasKey(x => new { x.Id });
            e.Property(x => x.Id).ValueGeneratedNever();
            e.HasIndex(x => new { x.OrderId, x.ProductId }).IsUnique();
            e.Property(x => x.Price).IsRequired().HasColumnType("decimal(18,2)");
            e.Property(x => x.Quantity).IsRequired();
            e.Property(x => x.Discount).IsRequired(false);
            e.HasOne(x => x.Order).WithMany(o => o.OrderGames).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Comment>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Name)
                .IsRequired();

            e.Property(x => x.Body)
                .IsRequired();

            e.Property(x => x.CreatedAt)
                .IsRequired();

            e.HasOne(x => x.Game)
                .WithMany(g => g.Comments)
                .HasForeignKey(x => x.GameId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.ParentComment)
                .WithMany(x => x.ChildComments)
                .HasForeignKey(x => x.ParentCommentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserBan>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.UserName)
                .IsRequired();

            e.HasIndex(x => x.UserName)
                .IsUnique();
        });

        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Email).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();

            e.Property(x => x.DisplayName).IsRequired();

            e.Property(x => x.CreatedAt).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            e.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);

            e.HasMany(x => x.UserNotificationMethods)
                .WithOne(x => x.AppUser)
                .HasForeignKey(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserNotificationMethod>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.AppUserId).IsRequired();

            e.Property(x => x.NotificationMethod)
                .HasConversion(
                    v => v.ToApiValue(),
                    v => NotificationMethodTypeExtensions.ParseApiValue(v))
                .IsRequired();

            e.HasIndex(x => new { x.AppUserId, x.NotificationMethod })
                .IsUnique();

            e.HasOne(x => x.AppUser)
                .WithMany(x => x.UserNotificationMethods)
                .HasForeignKey(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Role>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Name).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<AccessRight>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Name).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<UserRole>(e =>
        {
            e.HasKey(x => new { x.AppUserId, x.RoleId });

            e.HasOne(x => x.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RoleAccessRight>(e =>
        {
            e.HasKey(x => new { x.RoleId, x.AccessRightId });

            e.HasOne(x => x.Role)
                .WithMany(r => r.RoleAccessRights)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.AccessRight)
                .WithMany(p => p.RoleAccessRights)
                .HasForeignKey(x => x.AccessRightId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder b)
    {
        var pMobile = Guid.Parse("0b7aa780-f68e-4e3d-929a-8bdd15bca81c");
        var pBrowser = Guid.Parse("94172cf2-16ff-4cd6-aa3a-b1fc05d22fc9");
        var pDesktop = Guid.Parse("38bc123f-983d-409a-be92-3e44a4decdaa");
        var pConsole = Guid.Parse("cf09a4dd-387f-41b0-82f2-30695d625070");

        b.Entity<Platform>().HasData(
            new Platform { Id = pMobile, Type = "Mobile" },
            new Platform { Id = pBrowser, Type = "Browser" },
            new Platform { Id = pDesktop, Type = "Desktop" },
            new Platform { Id = pConsole, Type = "Console" });

        var gStrategy = Guid.Parse("8a59b029-c739-452c-b61b-46926116d03e");
        var gRpg = Guid.Parse("8d1fc974-24ed-47db-8e46-fc49892558b7");
        var gSports = Guid.Parse("3668d77b-9b72-4b0b-8c0a-dbe17ff268fc");
        var gRaces = Guid.Parse("4bef1bcb-d585-4a28-9538-d524249fa322");
        var gAction = Guid.Parse("020d3507-b02f-42da-8b77-3b4ff732e715");
        var gAdventure = Guid.Parse("e18d52e4-afd1-4743-a855-de7d46bb191c");
        var gPuzzleAndSkill = Guid.Parse("f58b6c59-ea2f-454d-8ba5-05209258e243");

        b.Entity<Genre>().HasData(
            new Genre { Id = gStrategy, Name = "Strategy" },
            new Genre { Id = gRpg, Name = "RPG" },
            new Genre { Id = gSports, Name = "Sports" },
            new Genre { Id = gRaces, Name = "Races" },
            new Genre { Id = gAction, Name = "Action" },
            new Genre { Id = gAdventure, Name = "Adventure" },
            new Genre { Id = gPuzzleAndSkill, Name = "Puzzle & Skill" });

        var sRts = Guid.Parse("3379a261-21dd-4124-8dce-39bedbd12d5b");
        var sTbs = Guid.Parse("b4d0898c-c08d-4aef-9bb2-2d8a6944f3ac");
        var rRally = Guid.Parse("c7a6e591-1206-493e-b038-f26f690f17d2");
        var rArcade = Guid.Parse("72c512ed-55af-4677-b925-942b039cea18");
        var rFormula = Guid.Parse("c6f7d9a0-351b-4299-ae9a-a98ff4d5f251");
        var rOffroad = Guid.Parse("d252dc2a-a228-47bf-9fb5-1fe28156e0ce");
        var aFps = Guid.Parse("e75f3f9a-b5f7-48cd-9779-084e1e39353f");
        var aTps = Guid.Parse("229186db-47c3-467c-95ab-cd5f00d240fe");

        b.Entity<Genre>().HasData(
            new Genre { Id = sRts, Name = "RTS", ParentGenreId = gStrategy },
            new Genre { Id = sTbs, Name = "TBS", ParentGenreId = gStrategy },
            new Genre { Id = rRally, Name = "Rally", ParentGenreId = gRaces },
            new Genre { Id = rArcade, Name = "Arcade", ParentGenreId = gRaces },
            new Genre { Id = rFormula, Name = "Formula", ParentGenreId = gRaces },
            new Genre { Id = rOffroad, Name = "Off-road", ParentGenreId = gRaces },
            new Genre { Id = aFps, Name = "FPS", ParentGenreId = gAction },
            new Genre { Id = aTps, Name = "TPS", ParentGenreId = gAction });

        var roleAdminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var roleManagerId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var roleModeratorId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var roleUserId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var roleGuestId = Guid.Parse("55555555-5555-5555-5555-555555555555");

        b.Entity<Role>().HasData(
            new Role { Id = roleAdminId, Name = DefaultRoles.Administrator },
            new Role { Id = roleManagerId, Name = DefaultRoles.Manager },
            new Role { Id = roleModeratorId, Name = DefaultRoles.Moderator },
            new Role { Id = roleUserId, Name = DefaultRoles.User },
            new Role { Id = roleGuestId, Name = DefaultRoles.Guest });

        var permViewGameId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001");
        var permViewDeletedId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002");
        var permAddGameId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003");
        var permUpdateGameId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000004");
        var permDeleteGameId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000005");
        var permEditDeletedGameId = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000006");

        var permViewOrdersId = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000001");
        var permEditOrdersId = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000002");
        var permViewOrderHistoryId = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000003");
        var permShipOrderId = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000004");

        var permAddCommentId = Guid.Parse("cccccccc-0000-0000-0000-000000000001");
        var permDeleteCommentId = Guid.Parse("cccccccc-0000-0000-0000-000000000002");
        var permBanUsersId = Guid.Parse("cccccccc-0000-0000-0000-000000000003");
        var permManageCommentsOnDeletedGameId = Guid.Parse("cccccccc-0000-0000-0000-000000000004");

        var permViewUsersId = Guid.Parse("dddddddd-0000-0000-0000-000000000000");
        var permCreateUsersId = Guid.Parse("dddddddd-0000-0000-0000-000000000001");
        var permUpdateUsersId = Guid.Parse("dddddddd-0000-0000-0000-000000000003");
        var permDeleteUsersId = Guid.Parse("dddddddd-0000-0000-0000-000000000004");

        var permCreateRolesId = Guid.Parse("dddddddd-0000-0000-0000-000000000002");
        var permUpdateRolesId = Guid.Parse("dddddddd-0000-0000-0000-000000000005");
        var permDeleteRolesId = Guid.Parse("dddddddd-0000-0000-0000-000000000006");

        var permCreateGenresId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000001");
        var permUpdateGenresId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000002");
        var permDeleteGenresId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000003");

        var permCreatePlatformsId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000004");
        var permUpdatePlatformsId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000005");
        var permDeletePlatformsId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000006");

        var permCreatePublishersId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000007");
        var permUpdatePublishersId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000008");
        var permDeletePublishersId = Guid.Parse("eeeeeeee-0000-0000-0000-000000000009");

        b.Entity<AccessRight>().HasData(
            new AccessRight { Id = permViewGameId, Name = DefaultAccessRights.ViewGame },
            new AccessRight { Id = permViewDeletedId, Name = DefaultAccessRights.ViewDeletedGames },
            new AccessRight { Id = permAddGameId, Name = DefaultAccessRights.AddGame },
            new AccessRight { Id = permUpdateGameId, Name = DefaultAccessRights.UpdateGame },
            new AccessRight { Id = permDeleteGameId, Name = DefaultAccessRights.DeleteGame },
            new AccessRight { Id = permEditDeletedGameId, Name = DefaultAccessRights.EditDeletedGame },
            new AccessRight { Id = permCreateGenresId, Name = DefaultAccessRights.CreateGenre },
            new AccessRight { Id = permUpdateGenresId, Name = DefaultAccessRights.UpdateGenre },
            new AccessRight { Id = permDeleteGenresId, Name = DefaultAccessRights.DeleteGenre },
            new AccessRight { Id = permCreatePlatformsId, Name = DefaultAccessRights.CreatePlatform },
            new AccessRight { Id = permUpdatePlatformsId, Name = DefaultAccessRights.UpdatePlatform },
            new AccessRight { Id = permDeletePlatformsId, Name = DefaultAccessRights.DeletePlatform },
            new AccessRight { Id = permCreatePublishersId, Name = DefaultAccessRights.CreatePublisher },
            new AccessRight { Id = permUpdatePublishersId, Name = DefaultAccessRights.UpdatePublisher },
            new AccessRight { Id = permDeletePublishersId, Name = DefaultAccessRights.DeletePublisher },
            new AccessRight { Id = permViewOrdersId, Name = DefaultAccessRights.ViewOrders },
            new AccessRight { Id = permEditOrdersId, Name = DefaultAccessRights.EditOrders },
            new AccessRight { Id = permViewOrderHistoryId, Name = DefaultAccessRights.ViewOrderHistory },
            new AccessRight { Id = permShipOrderId, Name = DefaultAccessRights.ShipOrder },
            new AccessRight { Id = permAddCommentId, Name = DefaultAccessRights.AddComment },
            new AccessRight { Id = permDeleteCommentId, Name = DefaultAccessRights.DeleteComment },
            new AccessRight { Id = permBanUsersId, Name = DefaultAccessRights.BanUsers },
            new AccessRight { Id = permManageCommentsOnDeletedGameId, Name = DefaultAccessRights.ManageCommentsOnDeletedGame },
            new AccessRight { Id = permViewUsersId, Name = DefaultAccessRights.ViewUser },
            new AccessRight { Id = permCreateUsersId, Name = DefaultAccessRights.CreateUser },
            new AccessRight { Id = permUpdateUsersId, Name = DefaultAccessRights.UpdateUser },
            new AccessRight { Id = permDeleteUsersId, Name = DefaultAccessRights.DeleteUser },
            new AccessRight { Id = permCreateRolesId, Name = DefaultAccessRights.CreateRole },
            new AccessRight { Id = permUpdateRolesId, Name = DefaultAccessRights.UpdateRole },
            new AccessRight { Id = permDeleteRolesId, Name = DefaultAccessRights.DeleteRole });

        var guestPerms = new[]
        {
            permViewGameId,
        };

        var userPerms = new[]
        {
            permViewGameId,
            permAddCommentId,
        };

        var moderatorPerms = new[]
        {
            permViewGameId,
            permAddCommentId,
            permDeleteCommentId,
            permBanUsersId,
        };

        var managerPerms = new[]
        {
            permViewGameId,
            permAddGameId,
            permUpdateGameId,
            permDeleteGameId,
            permCreateGenresId,
            permUpdateGenresId,
            permDeleteGenresId,
            permCreatePlatformsId,
            permUpdatePlatformsId,
            permDeletePlatformsId,
            permCreatePublishersId,
            permUpdatePublishersId,
            permDeletePublishersId,
            permViewOrdersId,
            permEditOrdersId,
            permViewOrderHistoryId,
            permShipOrderId,
            permAddCommentId,
        };

        var adminPerms = new[]
        {
            permViewGameId,
            permViewDeletedId,
            permAddGameId,
            permUpdateGameId,
            permDeleteGameId,
            permEditDeletedGameId,
            permCreateGenresId,
            permUpdateGenresId,
            permDeleteGenresId,
            permCreatePlatformsId,
            permUpdatePlatformsId,
            permDeletePlatformsId,
            permCreatePublishersId,
            permUpdatePublishersId,
            permDeletePublishersId,
            permViewOrdersId,
            permEditOrdersId,
            permViewOrderHistoryId,
            permShipOrderId,
            permAddCommentId,
            permDeleteCommentId,
            permBanUsersId,
            permManageCommentsOnDeletedGameId,
            permViewUsersId,
            permCreateUsersId,
            permUpdateUsersId,
            permDeleteUsersId,
            permCreateRolesId,
            permUpdateRolesId,
            permDeleteRolesId,
        };

        var roleAccessRights = new List<RoleAccessRight>();

        roleAccessRights.AddRange(
            guestPerms.Select(pid => new RoleAccessRight
            {
                RoleId = roleGuestId,
                AccessRightId = pid,
            }));

        roleAccessRights.AddRange(
            userPerms.Select(pid => new RoleAccessRight
            {
                RoleId = roleUserId,
                AccessRightId = pid,
            }));

        roleAccessRights.AddRange(
            moderatorPerms.Select(pid => new RoleAccessRight
            {
                RoleId = roleModeratorId,
                AccessRightId = pid,
            }));

        roleAccessRights.AddRange(
            managerPerms.Select(pid => new RoleAccessRight
            {
                RoleId = roleManagerId,
                AccessRightId = pid,
            }));

        roleAccessRights.AddRange(
            adminPerms.Select(pid => new RoleAccessRight
            {
                RoleId = roleAdminId,
                AccessRightId = pid,
            }));

        b.Entity<RoleAccessRight>().HasData([.. roleAccessRights]);
    }
}
