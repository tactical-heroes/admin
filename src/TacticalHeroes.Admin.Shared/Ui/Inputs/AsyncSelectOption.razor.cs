using System.Linq.Expressions;

using Microsoft.AspNetCore.Components;

using MudBlazor;

namespace TacticalHeroes.Admin.Shared.Ui.Inputs;

public abstract partial class AsyncSelectOption<TId, TOption>(
    string label,
    string emptyText,
    string? createHref = null,
    string createText = "Создать") : CancelableComponentBase
    where TOption : SelectOption<TId>
{
    private MudAutocomplete<TId>? _autocomplete;
    private long _loadVersion;

    protected AsyncSelectOption(
        Func<string?, int, CancellationToken, Task<Result<IReadOnlyList<TOption>>>> loadAsync,
        string label,
        string emptyText,
        string? createHref = null,
        string createText = "Создать") : this(label, emptyText, createHref, createText)
    {
        LoadOptionsAsync = loadAsync;
    }

    protected AsyncSelectOption(
        Func<CancellationToken, Task<Result<IReadOnlyList<TOption>>>> loadAllAsync,
        string label,
        string emptyText,
        string? helperText = null) : this(CreateLocalSearch(loadAllAsync), label, emptyText)
    {
        HelperText = helperText;
    }

    protected Func<string?, int, CancellationToken, Task<Result<IReadOnlyList<TOption>>>> LoadOptionsAsync { get; init; } = null!;

    protected bool PreloadSelection { get; init; } = true;

    protected IReadOnlyDictionary<string, object>? AutocompleteAttributes { get; init; }

    private string Label { get; } = label;

    private string EmptyText { get; } = emptyText;

    private string? CreateHref { get; } = createHref;

    private string CreateText { get; } = createText;

    [Parameter]
    public int MaxItems { get; set; } = 20;

    [Parameter]
    public int MinCharacters { get; set; } = 3;

    [Parameter]
    public int DebounceInterval { get; set; } = 300;

    [Parameter]
    public int MaxLength { get; set; } = 128;

    [Parameter]
    public TId Value { get; set; } = default!;

    [Parameter]
    public EventCallback<TId> ValueChanged { get; set; }

    [Parameter]
    public Expression<Func<TId>>? For { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public string? SelectedName { get; set; }

    [Parameter]
    public EventCallback<string?> SelectedNameChanged { get; set; }

    [Parameter]
    public bool Error { get; set; }

    [Parameter]
    public string? ErrorText { get; set; }

    [Parameter]
    public string? HelperText { get; set; }

    [PersistentState(AllowUpdates = true)]
    public TOption? SelectedOption { get; set; }

    private IReadOnlyList<TOption> Options { get; set; } = [];

    private TId LoadedValue { get; set; } = default!;

    private string? LoadError { get; set; }

    private string? SearchError { get; set; }

    private bool IsLoading { get; set; }

    private bool IsSearchTooShort { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        if (PreloadSelection && !EqualityComparer<TId>.Default.Equals(Value, default) &&
            !EqualityComparer<TId>.Default.Equals(LoadedValue, Value) &&
            (SelectedOption is null || !EqualityComparer<TId>.Default.Equals(SelectedOption.Id, Value)))
        {
            await LoadAsync();
        }
    }

    private async Task LoadAsync()
    {
        var value = Value;
        long loadVersion = ++_loadVersion;
        LoadedValue = value;
        IsLoading = true;
        LoadError = null;

        try
        {
            var result = await LoadOptionsAsync(null, MaxItems, LifetimeToken);
            if (loadVersion != _loadVersion || !EqualityComparer<TId>.Default.Equals(Value, value))
            {
                return;
            }

            if (result.IsFailure)
            {
                LoadError = ApiErrorMessage.FromErrors(result.Errors);
                return;
            }

            Options = result.Value;
            SelectedOption = Options.FirstOrDefault(option => EqualityComparer<TId>.Default.Equals(option.Id, value));
        }
        finally
        {
            if (loadVersion == _loadVersion)
            {
                IsLoading = false;
            }
        }
    }

    private async Task<IEnumerable<TId>> SearchAsync(string? search, CancellationToken cancellationToken)
    {
        search = search?.Trim();
        search = string.IsNullOrEmpty(search) ? null : search;
        IsSearchTooShort = search is not null && search.Length < MinCharacters;
        if (IsSearchTooShort)
        {
            Options = [];
            SearchError = null;
            await InvokeAsync(StateHasChanged);
            return [];
        }

        using var source = CancellationTokenSource.CreateLinkedTokenSource(LifetimeToken, cancellationToken);
        var result = await LoadOptionsAsync(search, MaxItems, source.Token);
        source.Token.ThrowIfCancellationRequested();
        SearchError = result.IsFailure ? ApiErrorMessage.FromErrors(result.Errors) : null;
        Options = result.IsSuccess ? result.Value : [];
        await InvokeAsync(StateHasChanged);
        return Options.Select(option => option.Id);
    }

    private async Task SetValueAsync(TId id)
    {
        Value = id;
        SelectedOption = Options.FirstOrDefault(option => EqualityComparer<TId>.Default.Equals(option.Id, id))
            ?? (SelectedOption is not null && EqualityComparer<TId>.Default.Equals(SelectedOption.Id, id) ? SelectedOption : null);
        await ValueChanged.InvokeAsync(id);
        await SelectedNameChanged.InvokeAsync(SelectedOption?.Name);
    }

    protected virtual string GetName(TId id)
    {
        if (id is null)
        {
            return string.Empty;
        }

        var option = SelectedOption is not null && EqualityComparer<TId>.Default.Equals(SelectedOption.Id, id)
            ? SelectedOption
            : Options.FirstOrDefault(option => EqualityComparer<TId>.Default.Equals(option.Id, id));
        if (option is not null)
        {
            return GetOptionName(option);
        }

        return EqualityComparer<TId>.Default.Equals(Value, id) ? SelectedName ?? string.Empty : string.Empty;
    }

    protected virtual string GetOptionName(TOption option) => option.Name;

    private static Func<string?, int, CancellationToken, Task<Result<IReadOnlyList<TOption>>>> CreateLocalSearch(
        Func<CancellationToken, Task<Result<IReadOnlyList<TOption>>>> loadAllAsync)
    {
        IReadOnlyList<TOption>? catalog = null;
        return async (search, _, cancellationToken) =>
        {
            if (catalog is null)
            {
                var result = await loadAllAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
                if (result.IsFailure)
                {
                    return result;
                }

                catalog = result.Value;
            }

            return Result.Success<IReadOnlyList<TOption>>(search is null
                ? catalog
                : [.. catalog.Where(option => option.Name.Contains(search, StringComparison.OrdinalIgnoreCase))]);
        };
    }
}
