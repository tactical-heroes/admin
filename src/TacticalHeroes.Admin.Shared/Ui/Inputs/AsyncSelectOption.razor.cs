using System.Linq.Expressions;

using Microsoft.AspNetCore.Components;

using MudBlazor;

namespace TacticalHeroes.Admin.Shared.Ui.Inputs;

public abstract class AsyncSelectOption<TId, TOption>(
    string label,
    string emptyText,
    string? createHref = null,
    string createText = "Создать")
    : AsyncSelectOption<TId, TId, TOption>(static id => id, label, emptyText, createHref, createText)
    where TId : notnull
    where TOption : SelectOption<TId>
{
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

public abstract partial class AsyncSelectOption<TId, TValue, TOption>(
    Func<TId, TValue> toValue,
    string label,
    string emptyText,
    string? createHref = null,
    string createText = "Создать") : CancelableComponentBase
    where TId : notnull
    where TOption : SelectOption<TId>
{
    private MudAutocomplete<TValue>? _autocomplete;
    private long _loadVersion;

    protected Func<string?, int, CancellationToken, Task<Result<IReadOnlyList<TOption>>>> LoadOptionsAsync { get; init; } = null!;

    protected bool PreloadSelection { get; init; } = true;

    protected bool ShowId { get; init; }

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
    public TValue Value { get; set; } = default!;

    [Parameter]
    public EventCallback<TValue> ValueChanged { get; set; }

    [Parameter]
    public Expression<Func<TValue>>? For { get; set; }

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

    private TValue LoadedValue { get; set; } = default!;

    private string? LoadError { get; set; }

    private string? SearchError { get; set; }

    private bool IsLoading { get; set; }

    private bool IsSearchTooShort { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        if (PreloadSelection && !EqualityComparer<TValue>.Default.Equals(Value, default) &&
            !EqualityComparer<TValue>.Default.Equals(LoadedValue, Value) &&
            !Matches(SelectedOption, Value))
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
            if (loadVersion != _loadVersion || !EqualityComparer<TValue>.Default.Equals(Value, value))
            {
                return;
            }

            if (result.IsFailure)
            {
                LoadError = ApiErrorMessage.FromErrors(result.Errors);
                return;
            }

            Options = result.Value;
            SelectedOption = FindOption(value);
        }
        finally
        {
            if (loadVersion == _loadVersion)
            {
                IsLoading = false;
            }
        }
    }

    private async Task<IEnumerable<TValue>> SearchAsync(string? search, CancellationToken cancellationToken)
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
        return Options.Select(option => toValue(option.Id));
    }

    private bool Matches(TOption? option, TValue value) =>
        option is not null && EqualityComparer<TValue>.Default.Equals(toValue(option.Id), value);

    private TOption? FindOption(TValue value) => Options.FirstOrDefault(option => Matches(option, value));

    private async Task SetValueAsync(TValue value)
    {
        Value = value;
        SelectedOption = FindOption(value) ?? (Matches(SelectedOption, value) ? SelectedOption : null);
        await ValueChanged.InvokeAsync(value);
        await SelectedNameChanged.InvokeAsync(SelectedOption?.Name);
    }

    private string GetName(TValue value)
    {
        if (value is null || ShowId)
        {
            return value?.ToString() ?? string.Empty;
        }

        var option = Matches(SelectedOption, value) ? SelectedOption : FindOption(value);
        if (option is not null)
        {
            return GetOptionName(option);
        }

        return EqualityComparer<TValue>.Default.Equals(Value, value) ? SelectedName ?? string.Empty : string.Empty;
    }

    protected virtual string GetOptionName(TOption option) => option.Name;
}
