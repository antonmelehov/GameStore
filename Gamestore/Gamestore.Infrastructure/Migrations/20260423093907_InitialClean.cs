using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Gamestore.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InitialClean : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AccessRights",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AccessRights", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppUsers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Genres",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ParentGenreId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Genres", x => x.Id);
                table.ForeignKey(
                    name: "FK_Genres_Genres_ParentGenreId",
                    column: x => x.ParentGenreId,
                    principalTable: "Genres",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                Status = table.Column<int>(type: "int", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Platforms",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Type = table.Column<string>(type: "nvarchar(450)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Platforms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Publishers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CompanyName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                HomePage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Publishers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Roles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Roles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserBans",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                UserName = table.Column<string>(type: "nvarchar(450)", nullable: false),
                BannedUntil = table.Column<DateTime>(type: "datetime2", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserBans", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserNotificationMethods",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AppUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NotificationMethod = table.Column<string>(type: "nvarchar(450)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserNotificationMethods", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserNotificationMethods_AppUsers_AppUserId",
                    column: x => x.AppUserId,
                    principalTable: "AppUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Games",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Key = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                UnitInStock = table.Column<int>(type: "int", nullable: false),
                Discount = table.Column<int>(type: "int", nullable: false),
                PublisherId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                ViewCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                ActiveCommentsCount = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ImageBlobName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ImageContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Games", x => x.Id);
                table.ForeignKey(
                    name: "FK_Games_Publishers_PublisherId",
                    column: x => x.PublisherId,
                    principalTable: "Publishers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RoleAccessRights",
            columns: table => new
            {
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AccessRightId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoleAccessRights", x => new { x.RoleId, x.AccessRightId });
                table.ForeignKey(
                    name: "FK_RoleAccessRights_AccessRights_AccessRightId",
                    column: x => x.AccessRightId,
                    principalTable: "AccessRights",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RoleAccessRights_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserRoles",
            columns: table => new
            {
                AppUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserRoles", x => new { x.AppUserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_UserRoles_AppUsers_AppUserId",
                    column: x => x.AppUserId,
                    principalTable: "AppUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserRoles_Roles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "Roles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Comments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ParentCommentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsQuote = table.Column<bool>(type: "bit", nullable: false),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Comments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Comments_Comments_ParentCommentId",
                    column: x => x.ParentCommentId,
                    principalTable: "Comments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Comments_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GameGenres",
            columns: table => new
            {
                GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                GenreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GameGenres", x => new { x.GameId, x.GenreId });
                table.ForeignKey(
                    name: "FK_GameGenres_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GameGenres_Genres_GenreId",
                    column: x => x.GenreId,
                    principalTable: "Genres",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GamePlatforms",
            columns: table => new
            {
                GameId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PlatformId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GamePlatforms", x => new { x.GameId, x.PlatformId });
                table.ForeignKey(
                    name: "FK_GamePlatforms_Games_GameId",
                    column: x => x.GameId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GamePlatforms_Platforms_PlatformId",
                    column: x => x.PlatformId,
                    principalTable: "Platforms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderGames",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Discount = table.Column<int>(type: "int", nullable: true),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderGames", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderGames_Games_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Games",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_OrderGames_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "AccessRights",
            columns: ["Id", "Name"],
            values: new object[,]
            {
                { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), "game.view" },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000002"), "game.view.deleted" },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000003"), "game.create" },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000004"), "game.update" },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000005"), "game.delete" },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000006"), "game.deleted.edit" },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000001"), "order.view" },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000002"), "order.edit" },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000003"), "order.history.view" },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000004"), "order.ship" },
                { new Guid("cccccccc-0000-0000-0000-000000000001"), "comment.create" },
                { new Guid("cccccccc-0000-0000-0000-000000000002"), "comment.delete" },
                { new Guid("cccccccc-0000-0000-0000-000000000003"), "comment.ban" },
                { new Guid("cccccccc-0000-0000-0000-000000000004"), "comment.deleted.manage" },
                { new Guid("dddddddd-0000-0000-0000-000000000000"), "user.view" },
                { new Guid("dddddddd-0000-0000-0000-000000000001"), "user.create" },
                { new Guid("dddddddd-0000-0000-0000-000000000002"), "role.create" },
                { new Guid("dddddddd-0000-0000-0000-000000000003"), "user.update" },
                { new Guid("dddddddd-0000-0000-0000-000000000004"), "user.delete" },
                { new Guid("dddddddd-0000-0000-0000-000000000005"), "role.update" },
                { new Guid("dddddddd-0000-0000-0000-000000000006"), "role.delete" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000001"), "genre.create" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000002"), "genre.update" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000003"), "genre.delete" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000004"), "platform.create" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000005"), "platform.update" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000006"), "platform.delete" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000007"), "publisher.create" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000008"), "publisher.update" },
                { new Guid("eeeeeeee-0000-0000-0000-000000000009"), "publisher.delete" },
            });

        migrationBuilder.InsertData(
            table: "Genres",
            columns: ["Id", "Name", "ParentGenreId"],
            values: new object[,]
            {
                { new Guid("020d3507-b02f-42da-8b77-3b4ff732e715"), "Action", null },
                { new Guid("3668d77b-9b72-4b0b-8c0a-dbe17ff268fc"), "Sports", null },
                { new Guid("4bef1bcb-d585-4a28-9538-d524249fa322"), "Races", null },
                { new Guid("8a59b029-c739-452c-b61b-46926116d03e"), "Strategy", null },
                { new Guid("8d1fc974-24ed-47db-8e46-fc49892558b7"), "RPG", null },
                { new Guid("e18d52e4-afd1-4743-a855-de7d46bb191c"), "Adventure", null },
                { new Guid("f58b6c59-ea2f-454d-8ba5-05209258e243"), "Puzzle & Skill", null },
            });

        migrationBuilder.InsertData(
            table: "Platforms",
            columns: ["Id", "Type"],
            values: new object[,]
            {
                { new Guid("0b7aa780-f68e-4e3d-929a-8bdd15bca81c"), "Mobile" },
                { new Guid("38bc123f-983d-409a-be92-3e44a4decdaa"), "Desktop" },
                { new Guid("94172cf2-16ff-4cd6-aa3a-b1fc05d22fc9"), "Browser" },
                { new Guid("cf09a4dd-387f-41b0-82f2-30695d625070"), "Console" },
            });

        migrationBuilder.InsertData(
            table: "Roles",
            columns: ["Id", "Name"],
            values: new object[,]
            {
                { new Guid("11111111-1111-1111-1111-111111111111"), "Administrator" },
                { new Guid("22222222-2222-2222-2222-222222222222"), "Manager" },
                { new Guid("33333333-3333-3333-3333-333333333333"), "Moderator" },
                { new Guid("44444444-4444-4444-4444-444444444444"), "User" },
                { new Guid("55555555-5555-5555-5555-555555555555"), "Guest" },
            });

        migrationBuilder.InsertData(
            table: "Genres",
            columns: ["Id", "Name", "ParentGenreId"],
            values: new object[,]
            {
                { new Guid("229186db-47c3-467c-95ab-cd5f00d240fe"), "TPS", new Guid("020d3507-b02f-42da-8b77-3b4ff732e715") },
                { new Guid("3379a261-21dd-4124-8dce-39bedbd12d5b"), "RTS", new Guid("8a59b029-c739-452c-b61b-46926116d03e") },
                { new Guid("72c512ed-55af-4677-b925-942b039cea18"), "Arcade", new Guid("4bef1bcb-d585-4a28-9538-d524249fa322") },
                { new Guid("b4d0898c-c08d-4aef-9bb2-2d8a6944f3ac"), "TBS", new Guid("8a59b029-c739-452c-b61b-46926116d03e") },
                { new Guid("c6f7d9a0-351b-4299-ae9a-a98ff4d5f251"), "Formula", new Guid("4bef1bcb-d585-4a28-9538-d524249fa322") },
                { new Guid("c7a6e591-1206-493e-b038-f26f690f17d2"), "Rally", new Guid("4bef1bcb-d585-4a28-9538-d524249fa322") },
                { new Guid("d252dc2a-a228-47bf-9fb5-1fe28156e0ce"), "Off-road", new Guid("4bef1bcb-d585-4a28-9538-d524249fa322") },
                { new Guid("e75f3f9a-b5f7-48cd-9779-084e1e39353f"), "FPS", new Guid("020d3507-b02f-42da-8b77-3b4ff732e715") },
            });

        migrationBuilder.InsertData(
            table: "RoleAccessRights",
            columns: ["AccessRightId", "RoleId"],
            values: new object[,]
            {
                { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000004"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000005"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000006"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000004"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("cccccccc-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("cccccccc-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("cccccccc-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("cccccccc-0000-0000-0000-000000000004"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("dddddddd-0000-0000-0000-000000000000"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("dddddddd-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("dddddddd-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("dddddddd-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("dddddddd-0000-0000-0000-000000000004"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("dddddddd-0000-0000-0000-000000000005"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("dddddddd-0000-0000-0000-000000000006"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000001"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000002"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000003"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000004"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000005"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000006"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000007"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000008"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000009"), new Guid("11111111-1111-1111-1111-111111111111") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000003"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000004"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000005"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000001"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000002"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000003"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("bbbbbbbb-0000-0000-0000-000000000004"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("cccccccc-0000-0000-0000-000000000001"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000001"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000002"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000003"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000004"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000005"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000006"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000007"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000008"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("eeeeeeee-0000-0000-0000-000000000009"), new Guid("22222222-2222-2222-2222-222222222222") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new Guid("33333333-3333-3333-3333-333333333333") },
                { new Guid("cccccccc-0000-0000-0000-000000000001"), new Guid("33333333-3333-3333-3333-333333333333") },
                { new Guid("cccccccc-0000-0000-0000-000000000002"), new Guid("33333333-3333-3333-3333-333333333333") },
                { new Guid("cccccccc-0000-0000-0000-000000000003"), new Guid("33333333-3333-3333-3333-333333333333") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new Guid("44444444-4444-4444-4444-444444444444") },
                { new Guid("cccccccc-0000-0000-0000-000000000001"), new Guid("44444444-4444-4444-4444-444444444444") },
                { new Guid("aaaaaaaa-0000-0000-0000-000000000001"), new Guid("55555555-5555-5555-5555-555555555555") },
            });

        migrationBuilder.CreateIndex(
            name: "IX_AccessRights_Name",
            table: "AccessRights",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AppUsers_Email",
            table: "AppUsers",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Comments_GameId",
            table: "Comments",
            column: "GameId");

        migrationBuilder.CreateIndex(
            name: "IX_Comments_ParentCommentId",
            table: "Comments",
            column: "ParentCommentId");

        migrationBuilder.CreateIndex(
            name: "IX_GameGenres_GenreId",
            table: "GameGenres",
            column: "GenreId");

        migrationBuilder.CreateIndex(
            name: "IX_GamePlatforms_PlatformId",
            table: "GamePlatforms",
            column: "PlatformId");

        migrationBuilder.CreateIndex(
            name: "IX_Games_Key",
            table: "Games",
            column: "Key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Games_PublisherId",
            table: "Games",
            column: "PublisherId");

        migrationBuilder.CreateIndex(
            name: "IX_Genres_Name",
            table: "Genres",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Genres_ParentGenreId",
            table: "Genres",
            column: "ParentGenreId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderGames_OrderId_ProductId",
            table: "OrderGames",
            columns: ["OrderId", "ProductId"],
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OrderGames_ProductId",
            table: "OrderGames",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Platforms_Type",
            table: "Platforms",
            column: "Type",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Publishers_CompanyName",
            table: "Publishers",
            column: "CompanyName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RoleAccessRights_AccessRightId",
            table: "RoleAccessRights",
            column: "AccessRightId");

        migrationBuilder.CreateIndex(
            name: "IX_Roles_Name",
            table: "Roles",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserBans_UserName",
            table: "UserBans",
            column: "UserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserNotificationMethods_AppUserId_NotificationMethod",
            table: "UserNotificationMethods",
            columns: ["AppUserId", "NotificationMethod"],
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserRoles_RoleId",
            table: "UserRoles",
            column: "RoleId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Comments");

        migrationBuilder.DropTable(
            name: "GameGenres");

        migrationBuilder.DropTable(
            name: "GamePlatforms");

        migrationBuilder.DropTable(
            name: "OrderGames");

        migrationBuilder.DropTable(
            name: "RoleAccessRights");

        migrationBuilder.DropTable(
            name: "UserBans");

        migrationBuilder.DropTable(
            name: "UserNotificationMethods");

        migrationBuilder.DropTable(
            name: "UserRoles");

        migrationBuilder.DropTable(
            name: "Genres");

        migrationBuilder.DropTable(
            name: "Platforms");

        migrationBuilder.DropTable(
            name: "Games");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "AccessRights");

        migrationBuilder.DropTable(
            name: "AppUsers");

        migrationBuilder.DropTable(
            name: "Roles");

        migrationBuilder.DropTable(
            name: "Publishers");
    }
}
