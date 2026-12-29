using Microsoft.AspNetCore.Components;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Shared.Errors;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Ui;

public partial class FolderFields(FolderLookupApi lookup)
{
    [Parameter, EditorRequired]
    public FolderFormModel Model { get; set; } = null!;

    [Parameter, EditorRequired]
    public FormErrorState<FolderFormModel> Errors { get; set; } = null!;

    [Parameter, EditorRequired]
    public FolderAccess Access { get; set; } = null!;

    [Parameter]
    public Guid? FolderId { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    private MudAutocomplete<FolderOption>? _parentPicker;
    private int _parentPage = 1;
    private int _parentPages;
    private string? _search;

    private bool IsNew => !FolderId.HasValue;

    private string? SearchError { get; set; }

    private FolderOption? Parent => Model.ParentId is { } id
        ? new() { Id = id, Name = Model.ParentName ?? id.ToString() }
        : null;

    private void ChangeType(string type)
    {
        if (type != Model.AllowedFileType)
        {
            Model.AllowedFileType = type;
            Model.UserId = type == FolderTypes.Personal ? Access.CurrentUserId : null;
            ChangeParent(null);
        }
    }

    private void ChangeOwner(Guid? userId)
    {
        if (userId != Model.UserId)
        {
            Model.UserId = userId;
            ChangeParent(null);
        }
    }

    private void ChangeParent(FolderOption? parent)
    {
        _parentPage = 1;
        _parentPages = 0;
        SearchError = null;
        Model.ParentId = parent?.Id;
        Model.ParentName = parent?.Name;
    }

    private Task ChangeParentPageAsync(int page)
    {
        _parentPage = page;
        return _parentPicker!.OpenMenuAsync();
    }

    private async Task<IEnumerable<FolderOption>> SearchParentsAsync(
        string? text, CancellationToken cancellationToken)
    {
        string? search = text?.Trim();
        if (_search != search)
        {
            _parentPage = 1;
            _search = search;
        }

        var result = await lookup.GetParentsAsync(Model.AllowedFileType, Model.UserId,
            search?.Length >= 3 ? search : null, _parentPage, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        SearchError = result.IsFailure ? ApiErrorMessage.FromErrors(result.Errors) : null;
        _parentPages = result.IsSuccess ? result.Value.TotalPages : 0;
        await InvokeAsync(StateHasChanged);

        return result.IsFailure ? [] : result.Value.Items.Where(option => option.Id != FolderId &&
            (string.IsNullOrEmpty(search) || option.Name.Contains(search, StringComparison.OrdinalIgnoreCase)));
    }
}
