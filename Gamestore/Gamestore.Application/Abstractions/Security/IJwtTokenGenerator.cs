using System.Security.Claims;

namespace Gamestore.Application.Abstractions.Security;

public interface IJwtTokenGenerator
{
    string CreateToken(IEnumerable<Claim> claims);

    string CreateToken(
        Guid userId,
        string email,
        string displayName,
        IEnumerable<string> roles,
        IEnumerable<string> permissions);
}