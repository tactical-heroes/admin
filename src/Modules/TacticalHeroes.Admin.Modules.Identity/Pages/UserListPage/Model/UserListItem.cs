using MudBlazor;

using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.Identity.Pages.UserListPage.Model;

public sealed class UserListItem
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public bool IsConfirmed { get; set; }

    public UserStatus? Status { get; set; }

    public string StatusDisplayName { get; set; } = string.Empty;

    public Color StatusColor => Status switch
    {
        UserStatus.Active => Color.Success,
        UserStatus.Blocked => Color.Error,
        _ => Color.Default,
    };
}
