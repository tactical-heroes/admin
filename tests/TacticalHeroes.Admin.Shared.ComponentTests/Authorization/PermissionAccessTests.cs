using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Shared.ComponentTests.Authorization;

public sealed class PermissionAccessTests : BunitContext
{
    [Fact(DisplayName = "AuthorizeAsync should require exact permission when policy is evaluated")]
    public async Task AuthorizeAsync_Should_RequireExactPermission_When_PolicyIsEvaluated()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddPermissionPolicies(["identity.users.update"]);
        await using var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IAuthorizationService>();
        var granted = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("permission", "identity.users.update")], "Test"));
        var denied = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("permission", "identity.users.read"), new Claim("section", "identity")], "Test"));

        (await service.AuthorizeAsync(granted, null, "identity.users.update")).Succeeded.ShouldBeTrue();
        (await service.AuthorizeAsync(denied, null, "identity.users.update")).Succeeded.ShouldBeFalse();
        (await service.AuthorizeAsync(new ClaimsPrincipal(), null, "identity.users.update")).Succeeded.ShouldBeFalse();
    }

    [Theory(DisplayName = "AuthorizeAsync should apply the match mode when a composite policy is evaluated")]
    [InlineData(PermissionMatch.Any, true)]
    [InlineData(PermissionMatch.All, false)]
    public async Task AuthorizeAsync_Should_ApplyMatchMode_When_ACompositePolicyIsEvaluated(
        PermissionMatch match, bool allowSinglePermission)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddPermissionPolicy("ManageUsers", ["identity.users.read", "identity.users.update"], match);
        await using var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IAuthorizationService>();
        var read = new Claim(PermissionAccess.ClaimType, "identity.users.read");
        var update = new Claim(PermissionAccess.ClaimType, "identity.users.update");
        var single = new ClaimsPrincipal(new ClaimsIdentity([update], "Test"));
        var both = new ClaimsPrincipal(new ClaimsIdentity([read, update], "Test"));
        var neither = new ClaimsPrincipal(new ClaimsIdentity("Test"));
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity([read, update]));

        (await service.AuthorizeAsync(single, null, "ManageUsers")).Succeeded.ShouldBe(allowSinglePermission);
        (await service.AuthorizeAsync(both, null, "ManageUsers")).Succeeded.ShouldBeTrue();
        (await service.AuthorizeAsync(neither, null, "ManageUsers")).Succeeded.ShouldBeFalse();
        (await service.AuthorizeAsync(anonymous, null, "ManageUsers")).Succeeded.ShouldBeFalse();
    }

    [Theory(DisplayName = "AuthorizeAsync should deny access when a composite policy has no permissions")]
    [InlineData(PermissionMatch.Any)]
    [InlineData(PermissionMatch.All)]
    public async Task AuthorizeAsync_Should_DenyAccess_When_ACompositePolicyHasNoPermissions(PermissionMatch match)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddPermissionPolicy("ManageUsers", [], match);
        await using var provider = services.BuildServiceProvider();
        var service = provider.GetRequiredService<IAuthorizationService>();
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(PermissionAccess.ClaimType, "identity.users.read")], "Test"));

        var result = await service.AuthorizeAsync(user, null, "ManageUsers");

        result.Succeeded.ShouldBeFalse();
    }

    [Fact(DisplayName = "CurrentUserId should prefer the subject when both identifiers are present")]
    public void CurrentUserId_Should_PreferSubject_When_BothIdentifiersArePresent()
    {
        var id = Guid.NewGuid();
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()), new Claim("sub", id.ToString())], "Test"));

        user.CurrentUserId.ShouldBe(id);
    }

    [Fact(DisplayName = "CurrentUserId should use the name identifier when subject is missing")]
    public void CurrentUserId_Should_UseNameIdentifier_When_SubjectIsMissing()
    {
        var id = Guid.NewGuid();
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id.ToString())], "Test"));

        user.CurrentUserId.ShouldBe(id);
    }

    [Fact(DisplayName = "CurrentUserId should return null when subject is invalid")]
    public void CurrentUserId_Should_ReturnNull_When_SubjectIsInvalid()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("sub", "invalid"), new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())], "Test"));

        user.CurrentUserId.ShouldBeNull();
    }

    [Fact(DisplayName = "HasPermissions should reject claims when user is anonymous")]
    public void HasPermissions_Should_RejectClaims_When_UserIsAnonymous()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("sub", Guid.NewGuid().ToString()), new Claim("permission", "identity.users.read")]));

        user.CurrentUserId.ShouldBeNull();
        user.HasPermissions(["identity.users.read"], PermissionMatch.Any).ShouldBeFalse();
        user.HasPermissions(["identity.users.read"], PermissionMatch.All).ShouldBeFalse();
    }
}
