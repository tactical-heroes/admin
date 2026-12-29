using System.Linq.Expressions;

using Microsoft.AspNetCore.Components;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Shared.Errors;
using TacticalHeroes.Admin.Shared.Ui.Common;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Ui;

public partial class FolderSelect(FolderOptionsApi folderOptionsApi) : CancelableComponentBase
{
    private const int PageSize = 25;

    private MudAutocomplete<Guid?>? _autocomplete;
    private string? _search;

    [Parameter, EditorRequired]
    public string AllowedFileType { get; set; } = string.Empty;

    [Parameter]
    public Guid? UserId { get; set; }

    [Parameter]
    public Guid? ExcludedId { get; set; }

    [Parameter]
    public Guid? Value { get; set; }

    [Parameter]
    public EventCallback<Guid?> ValueChanged { get; set; }

    [Parameter]
    public Expression<Func<Guid?>>? For { get; set; }

    [Parameter]
    public string? SelectedName { get; set; }

    [Parameter]
    public EventCallback<string?> SelectedNameChanged { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool Error { get; set; }

    [Parameter]
    public string? ErrorText { get; set; }

    private IReadOnlyList<FolderSelectOption> Options { get; set; } = [];

    private int PageNumber { get; set; } = 1;

    private int TotalPages { get; set; }

    private string? SearchError { get; set; }

    private Task ChangePageAsync(int pageNumber)
    {
        PageNumber = pageNumber;
        return _autocomplete!.OpenMenuAsync();
    }

    private async Task<IEnumerable<Guid?>> SearchAsync(string? search, CancellationToken cancellationToken)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        if (_search != search)
        {
            PageNumber = 1;
            _search = search;
        }

        using var source = CancellationTokenSource.CreateLinkedTokenSource(LifetimeToken, cancellationToken);
        var result = await folderOptionsApi.SearchAsync(
            search?.Length >= 3 ? search : null, AllowedFileType, UserId, PageNumber, PageSize, source.Token);
        source.Token.ThrowIfCancellationRequested();

        SearchError = result.IsFailure ? ApiErrorMessage.FromErrors(result.Errors) : null;
        TotalPages = result.IsSuccess ? result.Value.TotalPages : 0;
        Options = result.IsSuccess ? result.Value.Items : [];
        await InvokeAsync(StateHasChanged);

        return Options.Where(option => option.Id != ExcludedId &&
                (search is null || option.Name.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .Select(option => (Guid?)option.Id);
    }

    private async Task SetValueAsync(Guid? id)
    {
        string? name = GetName(id);
        await ValueChanged.InvokeAsync(id);
        await SelectedNameChanged.InvokeAsync(name);
    }

    private string? GetName(Guid? id)
    {
        if (!id.HasValue)
        {
            return null;
        }

        return Options.FirstOrDefault(option => option.Id == id)?.Name ?? (id == Value ? SelectedName : null);
    }
}
