using MudBlazor;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.Identity.Pages.UserListPage.Model;

namespace TacticalHeroes.Admin.Modules.Identity.ComponentTests.Pages.UserListPage.Model;

public sealed class UserListItemTests
{
    [Theory(DisplayName = "StatusColor should return expected color when status is mapped")]
    [InlineData(UserStatus.Active, Color.Success)]
    [InlineData(UserStatus.Blocked, Color.Error)]
    [InlineData(null, Color.Default)]
    public void StatusColor_Should_ReturnExpectedColor_When_StatusIsMapped(
        UserStatus? status,
        Color expectedColor)
    {
        var user = new UserListItem
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            UserName = "user",
            IsConfirmed = true,
            Status = status,
        };

        user.StatusColor.ShouldBe(expectedColor);
    }
}
