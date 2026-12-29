using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

using TacticalHeroes.Admin.Client.App.Composition;
using TacticalHeroes.Admin.Client.App.Layout;

namespace TacticalHeroes.Admin.Client.ComponentTests.App.Layout;

public sealed class NavMenuTests : ClientComponentTestContext
{
    [Fact(DisplayName = "VisibleGroups should filter resources and modules when permissions are limited")]
    public void VisibleGroups_Should_FilterResourcesAndModules_When_PermissionsAreLimited()
    {
        var authorization = AddAuthorization();
        authorization.SetAuthorized("Reader");
        authorization.SetClaims(new System.Security.Claims.Claim("permission", "compendium.factions.read"));

        var component = Render<NavMenu>();

        component.FindAll("details").Count.ShouldBe(1);
        component.FindAll("a").Select(link => link.GetAttribute("href")).ShouldBe(["/", "/factions"]);
        authorization.SetClaims(new System.Security.Claims.Claim("section", "identity"));
        component.WaitForAssertion(() => component.FindAll("details").ShouldBeEmpty());
    }

    [Theory(DisplayName = "VisibleGroups should show files when one read permission is granted")]
    [InlineData("file-manager.personal-files.read.own")]
    [InlineData("file-manager.personal-files.read.all")]
    [InlineData("file-manager.avatars.read")]
    public void VisibleGroups_Should_ShowFiles_When_OneReadPermissionIsGranted(string permission)
    {
        var authorization = AddAuthorization();
        authorization.SetAuthorized("Reader");
        authorization.SetClaims(new System.Security.Claims.Claim("permission", permission));

        var component = Render<NavMenu>();

        component.FindAll("a").Select(link => link.GetAttribute("href")).ShouldBe(["/", "/files"]);
    }

    [Theory(DisplayName = "IsCurrentGroup should expand matching module when route is rendered")]
    [InlineData("/factions", true, false, false)]
    [InlineData("/heroes/new", true, false, false)]
    [InlineData("/USERS/123?email=test#details", false, false, true)]
    [InlineData("/users-extra", false, false, false)]
    [InlineData("/", false, false, false)]
    [InlineData("/files?folderId=123", false, true, false)]
    public void IsCurrentGroup_Should_ExpandMatchingModule_When_RouteIsRendered(
        string path, bool compendium, bool fileManager, bool identity)
    {
        var authorization = AddAuthorization();
        authorization.SetAuthorized("Administrator");
        authorization.SetClaims([.. AdminModules.NavigationGroups.SelectMany(group => group.Items)
            .SelectMany(item => item.AnyOfPermissions)
            .Select(permission => new System.Security.Claims.Claim("permission", permission))]);
        Services.GetRequiredService<NavigationManager>().NavigateTo(path);

        var component = Render<NavMenu>();

        component.FindAll("details").Select(group => group.HasAttribute("open")).ShouldBe([compendium, fileManager, identity]);
        component.Find("nav").GetAttribute("aria-label").ShouldBe("Основная навигация");
    }
}
