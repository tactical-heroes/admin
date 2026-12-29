using Microsoft.AspNetCore.Components;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Shared.Errors;
using TacticalHeroes.Admin.Shared.Ui.Common;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Ui;

public partial class FolderOwnerPicker(FolderLookupApi lookup) : CancelableComponentBase
{
    [Parameter, EditorRequired]
    public FolderAccess Access { get; set; } = null!;

    [Parameter]
    public Guid? Value { get; set; }

    [Parameter]
    public EventCallback<Guid?> ValueChanged { get; set; }

    [Parameter]
    public bool Required { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public string? ErrorText { get; set; }

    private FolderOption? Selected { get; set; }

    private string? SearchError { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        if (!Access.ReadUsers || Value == Selected?.Id)
        {
            return;
        }

        SearchError = null;
        Selected = null;
        if (Value is not { } id)
        {
            return;
        }

        Selected = new() { Id = id, Name = id == Access.CurrentUserId ? "Я" : id.ToString() };
        if (id != Access.CurrentUserId)
        {
            var result = await lookup.GetOwnerAsync(id, LifetimeToken);
            if (Value == id && result.IsSuccess)
            {
                Selected = result.Value;
            }
        }
    }

    private async Task<IEnumerable<FolderOption>> SearchAsync(string? text, CancellationToken cancellationToken)
    {
        string? search = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        var result = await lookup.GetOwnersAsync(search, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        SearchError = result.IsFailure ? ApiErrorMessage.FromErrors(result.Errors) : null;
        await InvokeAsync(StateHasChanged);
        IEnumerable<FolderOption> options = result.IsSuccess ? result.Value : [];
        return search is null && Access.CurrentUserId is { } id
            ? options.Where(option => option.Id != id).Prepend(new() { Id = id, Name = "Я" })
            : options;
    }

    private Task SelectAsync(FolderOption? option)
    {
        Selected = option;
        return ValueChanged.InvokeAsync(option?.Id);
    }
}
