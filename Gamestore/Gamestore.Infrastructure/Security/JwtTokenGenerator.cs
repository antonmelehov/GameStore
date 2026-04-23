using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Gamestore.Application.Abstractions.Security;
using Gamestore.Application.Common.Auth;
using Gamestore.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Gamestore.Infrastructure.Security;

public sealed class JwtTokenGenerator(IOptions<JwtOptions> options) : IJwtTokenGenerator
{
    private readonly JwtOptions _options = options.Value;

    public string CreateToken(IEnumerable<Claim> claims)
    {
        if (string.IsNullOrWhiteSpace(_options.SigningKey))
        {
            throw new InvalidOperationException("JWT signing key is not configured (Jwt:SigningKey).");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var now = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now,
            expires: now.AddMinutes(_options.ExpiresMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string CreateToken(
        Guid userId,
        string email,
        string displayName,
        IEnumerable<string> roles,
        IEnumerable<string> permissions)
    {
        var claims = BuildClaims(userId, email, displayName, roles, permissions);
        return CreateToken(claims);
    }

    private static List<Claim> BuildClaims(
        Guid userId,
        string email,
        string displayName,
        IEnumerable<string> roles,
        IEnumerable<string> permissions)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("UserId is required.", nameof(userId));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            displayName = email.Trim();
        }

        var list = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Email, email.Trim()),
            new(ClaimTypes.Name, displayName.Trim()),
        };

        foreach (var role in roles
                     .Where(r => !string.IsNullOrWhiteSpace(r))
                     .Select(r => r.Trim())
                     .Distinct(StringComparer.Ordinal))
        {
            list.Add(new Claim(ClaimTypes.Role, role));
        }

        foreach (var perm in permissions
                     .Where(p => !string.IsNullOrWhiteSpace(p))
                     .Select(p => p.Trim())
                     .Distinct(StringComparer.Ordinal))
        {
            list.Add(new Claim(AuthClaimTypes.Permission, perm));
        }

        return list;
    }
}