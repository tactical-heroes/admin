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

    protected override async Task OnInitializedAsync()
    {
        User = (await authentication.GetAuthenticationStateAsync()).User;
        if (Model.AllowedFileType is null)
        {
            Model.ChangeType(User.CanCreatePersonalFolders ? FileType.Personal : FileType.Avatar, User.CurrentUserId);
        }
    }
}
