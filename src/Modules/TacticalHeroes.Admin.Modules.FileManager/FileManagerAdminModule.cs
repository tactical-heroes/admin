using System.Reflection;

using Microsoft.Extensions.DependencyInjection;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Api;
using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager;

public static class FileManagerAdminModule
{
    public const string ReadFolders = "ReadFolders";
    public const string CreateFolders = "CreateFolders";

    internal static IReadOnlyList<string> ReadPermissions { get; } =
        [Permissions.Avatars.Read, Permissions.PersonalFiles.ReadOwn, Permissions.PersonalFiles.ReadAll];

    internal static IReadOnlyList<string> CreatePermissions { get; } =
        [Permissions.Avatars.Create, Permissions.PersonalFiles.CreateOwn, Permissions.PersonalFiles.CreateAll];

    public static Assembly Assembly { get; } = typeof(FileManagerAdminModule).Assembly;

    public static IReadOnlyList<AdminNavigationGroup> NavigationGroups { get; } =
    [
        new("Файловый менеджер",
        [
            new("Папки", FileManagerRoutes.Folders, Icons.Material.Filled.Folder, ReadPermissions),
        ]),
    ];

    public static IServiceCollection AddFileManagerAdminModule(
        this IServiceCollection services)
    {
        services.AddPermissionPolicies(Permissions.All);
        services.AddAuthorizationCore(options =>
        {
            options.AddPolicy(ReadFolders, policy => policy.RequireAuthenticatedUser()
                .RequireClaim(PermissionAccess.ClaimType, ReadPermissions));
            options.AddPolicy(CreateFolders, policy => policy.RequireAuthenticatedUser()
                .RequireClaim(PermissionAccess.ClaimType, CreatePermissions));
        });
        services.AddScoped<FolderListApi>();
        services.AddScoped<CreateFolderApi>();
        services.AddScoped<UpdateFolderApi>();
        services.AddScoped<FolderOptionsApi>();
        services.AddScoped<OwnerOptionsApi>();

        return services;
    }
}
