using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests;

public sealed class FileManagerAdminModuleTests
{
    [Theory(DisplayName = "AddFileManagerAdminModule should allow any read permission when browsing folders")]
    [InlineData(Permissions.Avatars.Read, true)]
    [InlineData(Permissions.PersonalFiles.ReadOwn, true)]
    [InlineData(Permissions.PersonalFiles.ReadAll, true)]
    [InlineData(Permissions.PersonalFiles.CreateAll, false)]
    public async Task AddFileManagerAdminModule_Should_AllowAnyReadPermission_When_BrowsingFolders(
        string permission, bool expected)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddFileManagerAdminModule();
        await using var provider = services.BuildServiceProvider();
        var authorization = provider.GetRequiredService<IAuthorizationService>();
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(PermissionAccess.ClaimType, permission)], "Test"));

        var result = await authorization.AuthorizeAsync(user, null, FileManagerAdminModule.BrowsePolicy);

        result.Succeeded.ShouldBe(expected);
    }

    [Theory(DisplayName = "AddFileManagerAdminModule should register exact policies when permissions are evaluated")]
    [InlineData("file-manager.avatars.read")]
    [InlineData("file-manager.avatars.create")]
    [InlineData("file-manager.avatars.update")]
    [InlineData("file-manager.avatars.delete")]
    [InlineData("file-manager.personal-files.read.own")]
    [InlineData("file-manager.personal-files.read.all")]
    [InlineData("file-manager.personal-files.create.own")]
    [InlineData("file-manager.personal-files.create.all")]
    [InlineData("file-manager.personal-files.update.own")]
    [InlineData("file-manager.personal-files.update.all")]
    [InlineData("file-manager.personal-files.delete.own")]
    [InlineData("file-manager.personal-files.delete.all")]
    public async Task AddFileManagerAdminModule_Should_RegisterExactPolicies_When_PermissionsAreEvaluated(
        string permission)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddFileManagerAdminModule();
        await using var provider = services.BuildServiceProvider();
        var authorization = provider.GetRequiredService<IAuthorizationService>();
        var granted = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(PermissionAccess.ClaimType, permission)], "Test"));
        var otherPermissions = Permissions.All
            .Where(code => code != permission)
            .Select(code => new Claim(PermissionAccess.ClaimType, code));
        var denied = new ClaimsPrincipal(new ClaimsIdentity(otherPermissions, "Test"));

        var allowed = await authorization.AuthorizeAsync(granted, null, permission);
        var rejected = await authorization.AuthorizeAsync(denied, null, permission);

        allowed.Succeeded.ShouldBeTrue();
        rejected.Succeeded.ShouldBeFalse();
    }
}
