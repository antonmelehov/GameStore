using Gamestore.Application.Abstractions.Integration;
using Gamestore.Application.Features.Users.Auth;

namespace Gamestore.Application.Abstractions.Auth;

public interface IUserAuthSnapshotService
{
    Task<UserAuthSnapshot> GetOrCreateSnapshotAsync(AuthUserInfo authUser, CancellationToken ct = default);
}