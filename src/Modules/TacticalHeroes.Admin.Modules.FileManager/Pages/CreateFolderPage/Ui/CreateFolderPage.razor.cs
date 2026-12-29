using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Api;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Ui;

public partial class CreateFolderPage(
    CreateFolderApi createFolderApi,
    AuthenticationStateProvider authentication,
    ISnackbar snackbar,
    NavigationManager navigation)
    : MudCreateFormComponentBase<FolderFormModel, FolderFormModelValidator>(
        createFolderApi.CreateAsync,
        "Папка создана",
        FileManagerRoutes.Folder,
        snackbar,
        navigation)
{
    private FolderAccess Access { get; set; } = new(new());

    protected override Func<Guid, string> SuccessRoute => Access.CanRead(Model.AllowedFileType, Model.UserId)
        ? base.SuccessRoute
        : _ => Access.ReadAvatars || Access.ReadPersonal ? FileManagerRoutes.Folders : "/";

    protected override async Task OnInitializedAsync()
    {
        Access = new((await authentication.GetAuthenticationStateAsync()).User);
        if (string.IsNullOrEmpty(Model.AllowedFileType))
        {
            bool personal = Access.CanWritePersonal(true);
            Model.AllowedFileType = personal ? FolderTypes.Personal : FolderTypes.Avatar;
            Model.UserId = personal ? Access.CurrentUserId : null;
        }
    }
}
