using System.Reflection;

using TacticalHeroes.Admin.Modules.Compendium;
using TacticalHeroes.Admin.Modules.FileManager;
using TacticalHeroes.Admin.Modules.Identity;

namespace TacticalHeroes.Admin.Client.App.Composition;

public static class AdminModules
{
    public static IReadOnlyList<Assembly> Assemblies { get; } =
    [
        CompendiumAdminModule.Assembly,
        FileManagerAdminModule.Assembly,
        IdentityAdminModule.Assembly,
    ];

    public static IReadOnlyList<AdminNavigationGroup> NavigationGroups { get; } =
    [
        .. CompendiumAdminModule.NavigationGroups,
        .. FileManagerAdminModule.NavigationGroups,
        .. IdentityAdminModule.NavigationGroups,
    ];

    internal static IServiceCollection AddAdminModules(
        this IServiceCollection services)
    {
        services.AddCompendiumAdminModule();
        services.AddFileManagerAdminModule();
        services.AddIdentityAdminModule();

        return services;
    }
}
