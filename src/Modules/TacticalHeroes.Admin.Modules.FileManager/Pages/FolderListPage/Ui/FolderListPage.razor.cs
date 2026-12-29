using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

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

    private FolderAccess Access { get; set; } = new(new());

    private bool MultipleTypes => Access.ReadAvatars && Access.ReadPersonal;

    private string? FilterType
    {
        get
        {
            if (MultipleTypes)
            {
                return AllowedFileType;
            }

            return Access.ReadAvatars ? FolderTypes.Avatar : FolderTypes.Personal;
        }
    }

    protected override FolderListFilter AppliedFilter => new()
    {
        Search = Search?.Trim(),
        AllowedFileType = FilterType,
        UserId = FilterType == FolderTypes.Personal && Access.ReadAll ? UserId : null,
    };

    protected override async Task OnInitializedAsync()
    {
        Access = new((await authentication.GetAuthenticationStateAsync()).User);
    }

    private void ApplySearch()
    {
        string? text = FilterDraft.Search?.Trim();
        if (text is { Length: > 0 and < 3 or > 255 })
        {
            return;
        }

        FilterDraft.Search = text;
        if (FilterDraft.AllowedFileType != FolderTypes.Personal)
        {
            FilterDraft.UserId = null;
        }

        ApplyFilter();
    }

    private Task<Result> DeleteFolderAsync(Guid id, CancellationToken cancellationToken) =>
        folderListApi.DeleteAsync(id, cancellationToken);
}
