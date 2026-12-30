using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using MudBlazor;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;
using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui;

public partial class UpdateFolderPage(
    UpdateFolderApi updateFolderApi,
    AuthenticationStateProvider authentication,
    ISnackbar snackbar,
    NavigationManager navigation)
    : MudUpdateFormComponentBase<UpdateFolderFormModel, UpdateFolderFormModelValidator>(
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

    private void ChangeType(FileType? type)
    {
        if (Model.AllowedFileType != type)
        {
            Model.AllowedFileType = type;
            Model.UserId = type == FileType.Personal ? User.CurrentUserId : null;
            Model.ParentId = null;
            Model.ParentName = null;
        }
    }

    private void ChangeOwner(Guid? userId)
    {
        if (Model.UserId != userId)
        {
            Model.UserId = userId;
            Model.ParentId = null;
            Model.ParentName = null;
        }
    }
}
