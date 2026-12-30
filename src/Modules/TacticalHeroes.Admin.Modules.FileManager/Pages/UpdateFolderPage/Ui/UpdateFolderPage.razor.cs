using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Api;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui;

public partial class UpdateFolderPage(
    UpdateFolderApi updateFolderApi,
    AuthenticationStateProvider authentication,
    ISnackbar snackbar,
    NavigationManager navigation)
    : MudUpdateFormComponentBase<FolderFormModel, FolderFormModelValidator>(
        updateFolderApi.GetAsync,
        updateFolderApi.UpdateAsync,
        "Папка сохранена",
        FileManagerRoutes.Folders,
        snackbar,
        navigation)
{
    private ClaimsPrincipal User { get; set; } = new();

    private bool CanEdit => User.CanUpdateFolder(Model.AllowedFileType, Model.UserId);

    protected override async Task OnInitializedAsync()
    {
        User = (await authentication.GetAuthenticationStateAsync()).User;
    }
}
