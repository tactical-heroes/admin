using System.Reflection;

using Microsoft.Extensions.DependencyInjection;

using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager;

public static class FileManagerAdminModule
{
    public static Assembly Assembly { get; } = typeof(FileManagerAdminModule).Assembly;

    public static IReadOnlyList<AdminNavigationGroup> NavigationGroups { get; } = [];

    public static IServiceCollection AddFileManagerAdminModule(
        this IServiceCollection services)
    {
        services.AddPermissionPolicies(Permissions.All);

        return services;
    }
}
