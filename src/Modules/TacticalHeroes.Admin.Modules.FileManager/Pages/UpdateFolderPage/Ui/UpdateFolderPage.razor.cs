using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;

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
    private FolderAccess Access { get; set; } = new(new());

    private bool CanEdit => Access.CanUpdate(Model.AllowedFileType, Model.UserId);

    protected override async Task OnInitializedAsync()
    {
        Access = new((await authentication.GetAuthenticationStateAsync()).User);
    }

    private void ChangeType(string type)
    {
        if (Model.AllowedFileType != type)
        {
            Model.AllowedFileType = type;
            Model.UserId = type == FolderTypes.Personal ? Access.CurrentUserId : null;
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
