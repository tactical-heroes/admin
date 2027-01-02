using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using TacticalHeroes.Admin.Modules.FileManager.Entities.FileTypes.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;
using TacticalHeroes.Admin.Shared.Authorization;
using TacticalHeroes.Admin.Shared.Errors;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Ui;

public partial class FolderListPage(
    FolderListApi folderListApi,
    FileTypesApi fileTypesApi,
    AuthenticationStateProvider authentication,
    NavigationManager navigation)
    : MudPagedListComponentBase<FolderListItem, FolderListFilter, FolderListResult>(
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

    [PersistentState(AllowUpdates = true)]
    public List<SelectOption<string>>? FileTypes { get; set; }

    [PersistentState(AllowUpdates = true)]
    public string? FileTypesError { get; set; }

    private ClaimsPrincipal User { get; set; } = new();

    private bool CanFilterOwner => User.HasPermission(Permissions.PersonalFiles.ReadAll);

    private string? FilterType => FileTypes is [var onlyType]
        ? onlyType.Id
        : FileTypes?.FirstOrDefault(type => string.Equals(type.Id, AllowedFileType, StringComparison.OrdinalIgnoreCase))?.Id;

    protected override FolderListFilter AppliedFilter => new()
    {
        Search = Search?.Trim(),
        AllowedFileType = FilterType,
        UserId = CanFilterOwner ? UserId : null
    };

    protected override async Task OnInitializedAsync()
    {
        User = (await authentication.GetAuthenticationStateAsync()).User;
        if (FileTypes is null && FileTypesError is null)
        {
            await LoadFileTypesAsync();
        }
    }

    private async Task LoadFileTypesAsync()
    {
        var result = await fileTypesApi.GetAllAsync(LifetimeToken);
        FileTypes = result.IsSuccess ? [.. result.Value] : null;
        FileTypesError = result.IsFailure ? ApiErrorMessage.FromErrors(result.Errors) : null;
    }

    private async Task ReloadAsync()
    {
        if (FileTypes is null)
        {
            await LoadFileTypesAsync();
            FilterDraft = AppliedFilter;
        }

        await LoadPageAsync();
    }

    private void ApplySearch()
    {
        string? text = FilterDraft.Search?.Trim();
        if (text is { Length: > 0 and < 3 or > 255 })
        {
            return;
        }

        FilterDraft.Search = text;
        ApplyFilter();
    }

    private Task<Result> DeleteFolderAsync(Guid id, CancellationToken cancellationToken) =>
        folderListApi.DeleteAsync(id, cancellationToken);
}
