using Gamestore.Application.Common.Auth;
using Gamestore.Domain.Entities;

namespace Gamestore.WebApi.Infrastructure.Auth;

public static class AuthorizationServiceCollectionExtensions
{
    public static IServiceCollection AddGamestoreAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            foreach (var permission in DefaultAccessRights.All)
            {
                options.AddPolicy(permission, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim(AuthClaimTypes.Permission, permission);
                });
            }
        });
        return services;
    }
}