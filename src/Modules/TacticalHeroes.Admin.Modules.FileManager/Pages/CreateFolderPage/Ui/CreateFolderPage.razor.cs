using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using MudBlazor;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Model;
using TacticalHeroes.Admin.Shared.Authorization;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Ui;

public partial class CreateFolderPage(
    CreateFolderApi createFolderApi,
    AuthenticationStateProvider authentication,
    ISnackbar snackbar,
    NavigationManager navigation)
    : MudCreateFormComponentBase<CreateFolderFormModel, CreateFolderFormModelValidator>(
        createFolderApi.CreateAsync,
        "Папка создана",
        FileManagerRoutes.Folder,
        snackbar,
        navigation)
{
    private ClaimsPrincipal User { get; set; } = new();

    protected override Func<Guid, string> SuccessRoute => User.CanReadFolder(Model.AllowedFileType, Model.UserId)
        ? base.SuccessRoute
        : _ => User.HasPermissions(FileManagerAdminModule.ReadPermissions, PermissionMatch.Any)
            ? FileManagerRoutes.Folders
            : "/";

    protected override async Task OnInitializedAsync()
    {
        User = (await authentication.GetAuthenticationStateAsync()).User;
        if (Model.AllowedFileType is null)
        {
            bool personal = User.CanCreatePersonalFolders;
            Model.AllowedFileType = personal ? FileType.Personal : FileType.Avatar;
            Model.UserId = personal ? User.CurrentUserId : null;
        }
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
