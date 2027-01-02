using System.Security.Claims;

using Microsoft.Extensions.DependencyInjection;

namespace TacticalHeroes.Admin.Shared.Authorization;

public static class PermissionAccess
{
    public const string ClaimType = "permission";

    extension(ClaimsPrincipal user)
    {
        public Guid? CurrentUserId
        {
            get
            {
                if (user.Identity?.IsAuthenticated != true)
                {
                    return null;
                }

                string? subject = user.FindFirst("sub")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                return Guid.TryParse(subject, out var id) ? id : null;
            }
        }

        public bool HasPermission(string permission) =>
            user.Identity?.IsAuthenticated == true && user.HasClaim(ClaimType, permission);

        public bool HasPermissions(IReadOnlyCollection<string> permissions, PermissionMatch match) =>
            match switch
            {
                PermissionMatch.All => permissions.Count > 0 && permissions.All(user.HasPermission),
                PermissionMatch.Any => permissions.Any(user.HasPermission),
                _ => false,
            };
    }

    public static IServiceCollection AddPermissionPolicies(
        this IServiceCollection services,
        IEnumerable<string> permissions)
    {
        services.AddAuthorizationCore(options =>
        {
            foreach (string permission in permissions)
            {
                options.AddPolicy(permission, policy => policy
                    .RequireAuthenticatedUser()
                    .RequireClaim(ClaimType, permission));
            }
        });

        return services;
    }

    public static IServiceCollection AddPermissionPolicy(
        this IServiceCollection services,
        string policyName,
        IReadOnlyCollection<string> permissions,
        PermissionMatch match)
    {
        services.AddAuthorizationCore(options =>
        {
            options.AddPolicy(policyName, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(context => context.User.HasPermissions(permissions, match)));
        });

        return services;
    }
}
