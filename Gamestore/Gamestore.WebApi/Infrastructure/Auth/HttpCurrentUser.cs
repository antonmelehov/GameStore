using System.Security.Claims;
using Gamestore.Application.Abstractions.Auth;
using Gamestore.Application.Common.Auth;

namespace Gamestore.WebApi.Infrastructure.Auth;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public Guid? UserId
    {
        get
        {
            var raw = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public string Email => User?.FindFirstValue(ClaimTypes.Email) ?? string.Empty;

    public string Name => User?.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public bool HasPermission(string permission)
    {
        if (string.IsNullOrWhiteSpace(permission))
        {
            return false;
        }

        return User?.HasClaim(AuthClaimTypes.Permission, permission.Trim()) == true;
    }
}