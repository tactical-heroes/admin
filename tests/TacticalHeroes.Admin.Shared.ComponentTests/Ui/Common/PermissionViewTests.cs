using System.Security.Claims;

using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Shared.ComponentTests.Ui.Common;

public sealed class PermissionViewTests : BunitContext
{
    [Fact(DisplayName = "OnParametersSetAsync should update visibility when permissions change")]
    public void OnParametersSetAsync_Should_UpdateVisibility_When_PermissionsChange()
    {
        var authorization = AddAuthorization();
        authorization.SetAuthorized("Editor");
        authorization.SetClaims(new Claim("permission", "identity.users.read"));
        var component = Render<PermissionView>(parameters => parameters
            .Add(view => view.Permissions, ["identity.users.read", "identity.users.update"])
            .Add(view => view.ChildContent, "Edit user"));
        component.Markup.ShouldBeEmpty();

        authorization.SetClaims(
            new Claim("permission", "identity.users.read"), new Claim("permission", "identity.users.update"));

        component.WaitForAssertion(() => component.Markup.ShouldBe("Edit user"));
        authorization.SetNotAuthorized();
        component.WaitForAssertion(() => component.Markup.ShouldBeEmpty());
    }

    [Fact(DisplayName = "OnParametersSetAsync should accept a single grant only when matching any permission")]
    public void OnParametersSetAsync_Should_AcceptSingleGrant_When_MatchingAnyPermission()
    {
        var authorization = AddAuthorization();
        authorization.SetAuthorized("Editor");
        authorization.SetClaims(new Claim("permission", "identity.users.update"));

        var component = Render<PermissionView>(parameters => parameters
            .Add(view => view.Permissions, ["identity.users.read", "identity.users.update"])
            .Add(view => view.Match, PermissionMatch.Any)
            .Add(view => view.ChildContent, "Edit user"));

        component.Markup.ShouldBe("Edit user");
        component.Render(parameters => parameters.Add(view => view.Match, PermissionMatch.All));
        component.Markup.ShouldBeEmpty();
        component.Render(parameters => parameters.Add(view => view.Match, PermissionMatch.Any));
        component.Markup.ShouldBe("Edit user");
        authorization.SetClaims(new Claim("permission", "identity.roles.read"));
        component.WaitForAssertion(() => component.Markup.ShouldBeEmpty());
    }

    [Theory(DisplayName = "OnParametersSetAsync should hide content when no permissions are specified")]
    [InlineData(PermissionMatch.All)]
    [InlineData(PermissionMatch.Any)]
    public void OnParametersSetAsync_Should_HideContent_When_NoPermissionsAreSpecified(PermissionMatch match)
    {
        var authorization = AddAuthorization();
        authorization.SetAuthorized("Editor");

        var component = Render<PermissionView>(parameters => parameters
            .Add(view => view.Permissions, [])
            .Add(view => view.Match, match)
            .Add(view => view.ChildContent, "Edit user"));

        component.Markup.ShouldBeEmpty();
    }
}
