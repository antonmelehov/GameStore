namespace Gamestore.Application.Abstractions.Services;

public interface IUserAuthService
{
    Task<string> LoginAsync(string login, string password, bool internalAuth, CancellationToken ct = default);
}