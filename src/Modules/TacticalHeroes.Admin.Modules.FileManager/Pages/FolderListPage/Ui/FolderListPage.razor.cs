using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;
using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Ui;

public partial class FolderListPage(
    FolderListApi folderListApi,
    AuthenticationStateProvider authentication,
    NavigationManager navigation)
    : MudPagedListComponentBase<FolderListItem, FolderListFilter>(
        folderListApi.GetPageAsync,
        FileManagerRoutes.Folders,
        navigation)
{
    [SupplyParameterFromQuery]
    public string? Search { get; set; }

    [SupplyParameterFromQuery]
    public string? AllowedFileType { get; set; }

    [SupplyParameterFromQuery]
    public Guid? UserId { get; set; }

    private ClaimsPrincipal User { get; set; } = new();

    private IReadOnlyList<string> CreatePermissions => User.CurrentUserId.HasValue
        ? FileManagerAdminModule.CreatePermissions
        : [Permissions.Avatars.Create, Permissions.PersonalFiles.CreateAll];

    private bool MultipleTypes => User.HasPermission(Permissions.Avatars.Read) &&
        (User.HasPermission(Permissions.PersonalFiles.ReadAll) || User.HasPermission(Permissions.PersonalFiles.ReadOwn));

    private FileType? FilterType
    {
        get
        {
            if (MultipleTypes)
            {
                return AllowedFileType.TryParseSnakeCase(out FileType type) ? type : null;
            }

            return User.HasPermission(Permissions.Avatars.Read) ? FileType.Avatar : FileType.Personal;
        }
    }

    protected override FolderListFilter AppliedFilter => new()
    {
        Search = Search?.Trim(),
        AllowedFileType = FilterType,
        UserId = FilterType == FileType.Personal && User.HasPermission(Permissions.PersonalFiles.ReadAll) ? UserId : null,
    };

    protected override async Task OnInitializedAsync()
    {
        User = (await authentication.GetAuthenticationStateAsync()).User;
    }

    private void ApplySearch()
    {
        string? text = FilterDraft.Search?.Trim();
        if (text is { Length: > 0 and < 3 or > 255 })
        {
            return;
        }

        FilterDraft.Search = text;
        if (FilterDraft.AllowedFileType != FileType.Personal)
        {
            FilterDraft.UserId = null;
        }

        ApplyFilter();
    }

    private Task<Result> DeleteFolderAsync(Guid id, CancellationToken cancellationToken) =>
        folderListApi.DeleteAsync(id, cancellationToken);
}
