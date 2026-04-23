namespace Gamestore.Application.Abstractions.Integration;

public interface IAuthServiceClient
{
    Task<AuthUserInfo> AuthenticateAsync(string email, string password, CancellationToken ct = default);

    Task CreateUserAsync(
        string email,
        string firstName,
        string lastName,
        string password,
        CancellationToken ct = default);

    Task UpdateUserAsync(
        string originalEmail,
        string email,
        string firstName,
        string lastName,
        string password,
        CancellationToken ct = default);

    Task DeleteUserAsync(string email, CancellationToken ct = default);
}