using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Model;

using TacticalHeroes.Admin.Shared.Errors;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Ui;

public partial class CreateFolderPage(
    CreateFolderApi createFolderApi,
    FolderOptionsApi folders,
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

    private bool IsResolvingParent { get; set; }

    private string? ParentError { get; set; }

    protected override bool IsSaving => base.IsSaving || IsResolvingParent;

    protected override async Task OnInitializedAsync()
    {
        User = (await authentication.GetAuthenticationStateAsync()).User;
    }

    private async Task ChangeParentAsync(Guid? id)
    {
        ParentError = null;

        if (id is null)
        {
            Model.ParentId = null;
            Model.ParentName = null;
            return;
        }

        IsResolvingParent = true;
        try
        {
            var result = await folders.GetFolderAsync(id.Value, LifetimeToken);
            if (result.IsFailure)
            {
                ParentError = ApiErrorMessage.FromErrors(result.Errors);
                return;
            }

            var parent = result.Value;
            Model.ParentId = id;
            Model.ParentName = parent.Name;
            Model.AllowedFileType = parent.AllowedFileType;
            Model.UserId = parent.UserId;
        }
        finally
        {
            IsResolvingParent = false;
        }
    }
}
