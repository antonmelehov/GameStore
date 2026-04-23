namespace Gamestore.Application.Abstractions.Auth;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    Guid? UserId { get; }

    string Email { get; }

    string Name { get; }

    bool HasPermission(string permission);
}