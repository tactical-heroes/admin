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
