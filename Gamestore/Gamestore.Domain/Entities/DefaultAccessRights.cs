namespace Gamestore.Domain.Entities;

public static class DefaultAccessRights
{
    public const string ViewGame = "game.view";
    public const string ViewDeletedGames = "game.view.deleted";
    public const string AddGame = "game.create";
    public const string UpdateGame = "game.update";
    public const string DeleteGame = "game.delete";
    public const string EditDeletedGame = "game.deleted.edit";

    public const string CreateGenre = "genre.create";
    public const string UpdateGenre = "genre.update";
    public const string DeleteGenre = "genre.delete";

    public const string CreatePlatform = "platform.create";
    public const string UpdatePlatform = "platform.update";
    public const string DeletePlatform = "platform.delete";

    public const string CreatePublisher = "publisher.create";
    public const string UpdatePublisher = "publisher.update";
    public const string DeletePublisher = "publisher.delete";

    public const string ViewOrders = "order.view";
    public const string EditOrders = "order.edit";
    public const string ViewOrderHistory = "order.history.view";
    public const string ShipOrder = "order.ship";

    public const string AddComment = "comment.create";
    public const string DeleteComment = "comment.delete";
    public const string BanUsers = "comment.ban";
    public const string ManageCommentsOnDeletedGame = "comment.deleted.manage";

    public const string ViewUser = "user.view";
    public const string CreateUser = "user.create";
    public const string UpdateUser = "user.update";
    public const string DeleteUser = "user.delete";
    public const string CreateRole = "role.create";
    public const string UpdateRole = "role.update";
    public const string DeleteRole = "role.delete";

    public static readonly IReadOnlyList<string> All =
    [
        ViewGame,
        ViewDeletedGames,
        AddGame,
        UpdateGame,
        DeleteGame,
        EditDeletedGame,
        CreateGenre,
        UpdateGenre,
        DeleteGenre,
        CreatePlatform,
        UpdatePlatform,
        DeletePlatform,
        CreatePublisher,
        UpdatePublisher,
        DeletePublisher,
        ViewOrders,
        EditOrders,
        ViewOrderHistory,
        ShipOrder,
        AddComment,
        DeleteComment,
        BanUsers,
        ManageCommentsOnDeletedGame,
        CreateUser,
        UpdateUser,
        DeleteUser,
        CreateRole,
        UpdateRole,
        DeleteRole
    ];
}