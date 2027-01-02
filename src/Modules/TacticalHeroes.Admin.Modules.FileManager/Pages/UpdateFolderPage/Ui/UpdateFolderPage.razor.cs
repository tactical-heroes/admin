using System.Security.Claims;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using MudBlazor;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;

using TacticalHeroes.Admin.Shared.Errors;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui;

public partial class UpdateFolderPage(
    UpdateFolderApi updateFolderApi,
    FolderOptionsApi folders,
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

    private bool IsResolvingParent { get; set; }

    private string? ParentError { get; set; }

    protected override bool IsSaving => base.IsSaving || IsResolvingParent;

    private bool CanRename => Model.Actions.Contains(FileManagerAction.Rename);

    private bool CanMove => Model.Actions.Contains(FileManagerAction.Move);

    private bool CanChangeType => Model.Actions.Contains(FileManagerAction.ChangeType);

    private bool CanChangeOwner => Model.Actions.Contains(FileManagerAction.ChangeOwner) ||
        (CanChangeType && Model.AllowedFileType != Model.OriginalAllowedFileType);

    private bool CanEdit => CanRename || CanMove || CanChangeType || CanChangeOwner;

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

        var model = Model;
        IsResolvingParent = true;
        try
        {
            var result = await folders.GetFolderAsync(id.Value, LifetimeToken);
            if (!ReferenceEquals(model, Model))
            {
                return;
            }

            if (result.IsFailure)
            {
                ParentError = ApiErrorMessage.FromErrors(result.Errors);
                return;
            }

            var parent = result.Value;
            var changesType = parent.AllowedFileType != model.AllowedFileType;
            if ((changesType && !CanChangeType) || (!changesType && parent.UserId != model.UserId && !CanChangeOwner))
            {
                ParentError = "Тип файлов или владелец родительской папки недоступен для изменения.";
                return;
            }

            model.ParentId = id;
            model.ParentName = parent.Name;
            model.AllowedFileType = parent.AllowedFileType;
            model.UserId = parent.UserId;
        }
        finally
        {
            IsResolvingParent = false;
        }
    }
}
