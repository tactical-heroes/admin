using System.Reflection;

using Microsoft.Extensions.DependencyInjection;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Api;
using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager;

public static class FileManagerAdminModule
{
    public const string BrowsePolicy = "file-manager.browse";

    private static readonly string[] ReadPermissions =
    [
        Permissions.Avatars.Read,
        Permissions.PersonalFiles.ReadOwn,
        Permissions.PersonalFiles.ReadAll,
    ];

    public static Assembly Assembly { get; } = typeof(FileManagerAdminModule).Assembly;

    public static IReadOnlyList<AdminNavigationGroup> NavigationGroups { get; } =
    [
        new(
            "Файловый менеджер",
            [
                new(
                    "Файлы",
                    FileManagerRoutes.Files,
                    Icons.Material.Filled.Folder,
                    ReadPermissions),
            ]),
    ];

    public static IServiceCollection AddFileManagerAdminModule(
        this IServiceCollection services)
    {
        services.AddPermissionPolicies(Permissions.All);
        services.AddAuthorizationCore(options => options.AddPolicy(BrowsePolicy, policy => policy
            .RequireAuthenticatedUser()
            .RequireClaim(PermissionAccess.ClaimType, ReadPermissions)));
        services.AddScoped<FolderBrowserApi>();

        return services;
    }
}
