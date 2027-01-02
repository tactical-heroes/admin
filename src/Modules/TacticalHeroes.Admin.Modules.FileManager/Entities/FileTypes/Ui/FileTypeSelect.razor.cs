using System.Linq.Expressions;

using Microsoft.AspNetCore.Components;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.FileTypes.Api;
using TacticalHeroes.Admin.Shared.Errors;
using TacticalHeroes.Admin.Shared.Ui.Common;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.FileTypes.Ui;

public partial class FileTypeSelect(FileTypesApi api) : CancelableComponentBase
{
    [Parameter]
    public IReadOnlyList<SelectOption<string>>? Items { get; set; }

    [Parameter]
    public string? Value { get; set; }

    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    [Parameter]
    public Expression<Func<string?>>? For { get; set; }

    [Parameter]
    public Margin Margin { get; set; }

    [Parameter]
    public bool Clearable { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool Error { get; set; }

    [Parameter]
    public string? ErrorText { get; set; }

    [Parameter]
    public bool UseFirstAsDefault { get; set; }

    [PersistentState(AllowUpdates = true)]
    public List<SelectOption<string>>? LoadedItems { get; set; }

    [PersistentState(AllowUpdates = true)]
    public string? LoadError { get; set; }

    private bool IsLoading { get; set; }

    private IReadOnlyList<SelectOption<string>> Options => Items ?? LoadedItems ?? [];

    protected override Task OnInitializedAsync()
    {
        return Items is null && LoadedItems is null ? LoadAsync() : ApplyDefaultAsync();
    }

    private async Task LoadAsync()
    {
        IsLoading = true;
        LoadError = null;

        try
        {
            var result = await api.GetAllAsync(LifetimeToken);
            if (result.IsFailure)
            {
                LoadError = ApiErrorMessage.FromErrors(result.Errors);
                return;
            }

            LoadedItems = [.. result.Value];
            await ApplyDefaultAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private Task ApplyDefaultAsync()
    {
        return UseFirstAsDefault && Value is null && Options.Count > 0
            ? ValueChanged.InvokeAsync(Options[0].Id)
            : Task.CompletedTask;
    }

    private string GetDisplayName(string? code)
    {
        return Options.FirstOrDefault(option => option.Id == code)?.Name ?? code ?? string.Empty;
    }
}
