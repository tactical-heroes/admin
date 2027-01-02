using System.Diagnostics.CodeAnalysis;

using Microsoft.AspNetCore.Components;

using EmptyPagedListFilter = System.ValueTuple;

namespace TacticalHeroes.Admin.Shared.Ui.Lists;

public abstract class MudPagedListComponentBase<TItem>(
    Func<int, int, string[], CancellationToken, Task<Result<PaginationResult<TItem>>>> loadAsync,
    string listRoute,
    NavigationManager navigation)
    : MudPagedListComponentBase<TItem, EmptyPagedListFilter>(
        (pageNumber, pageSize, _, sorting, cancellationToken) =>
            loadAsync(pageNumber, pageSize, sorting, cancellationToken),
        listRoute,
        navigation)
{
    protected sealed override EmptyPagedListFilter AppliedFilter { get; } = new();
}

public abstract class MudPagedListComponentBase<
    TItem,
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TFilter>(
    Func<int, int, TFilter, string[], CancellationToken, Task<Result<PaginationResult<TItem>>>> loadAsync,
    string listRoute,
    NavigationManager navigation)
    : MudPagedListComponentBase<TItem, TFilter, PaginationResult<TItem>>(loadAsync, listRoute, navigation)
    where TFilter : notnull, new();

public abstract class MudPagedListComponentBase<
    TItem,
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TFilter,
    TPage>(
    Func<int, int, TFilter, string[], CancellationToken, Task<Result<TPage>>> loadAsync,
    string listRoute,
    NavigationManager navigation)
    : CancelableComponentBase
    where TFilter : notnull, new()
    where TPage : PaginationResult<TItem>
{
    private long _loadVersion;

    [SupplyParameterFromQuery(Name = "sort")]
    public string[]? Sort { get; set; }

    [PersistentState(AllowUpdates = true)]
    public string[]? LoadedSorting { get; set; }

    protected string[] AppliedSorting => [.. (Sort ?? []).Select(SortingQuery.Parse)];

    [SupplyParameterFromQuery(Name = "page")]
    public int? PageNumber { get; set; }

    [SupplyParameterFromQuery(Name = "pageSize")]
    public int? PageSize { get; set; }

    [PersistentState(AllowUpdates = true)]
    public TPage? Page { get; set; }

    [PersistentState(AllowUpdates = true)]
    public string? LoadError { get; set; }

    [PersistentState(AllowUpdates = true)]
    public int? LoadedPageNumber { get; set; }

    [PersistentState(AllowUpdates = true)]
    public int? LoadedPageSize { get; set; }

    [PersistentState(AllowUpdates = true)]
    public TFilter? LoadedFilter { get; set; }

    protected bool IsLoading { get; private set; }

    protected TFilter FilterDraft { get; set; } = default!;

    protected int CurrentPageNumber => PageNumber is > 0
        ? PageNumber.Value
        : 1;

    protected int CurrentPageSize => PaginationOptions.NormalizePageSize(PageSize);

    protected int TotalPages => Page?.TotalPages ?? 0;

    protected long TotalCount => Page?.TotalCount ?? 0;

    protected bool HasActiveFilter => !FiltersEqual(
        AppliedFilter,
        new TFilter());

    protected abstract TFilter AppliedFilter { get; }

    protected sealed override async Task OnParametersSetAsync()
    {
        await base.OnParametersSetAsync();
        FilterDraft = AppliedFilter;

        if (!MatchesCurrentRoute())
        {
            await LoadPageAsync();
        }
    }

    protected async Task LoadPageAsync()
    {
        int pageNumber = CurrentPageNumber;
        int pageSize = CurrentPageSize;
        TFilter filter = AppliedFilter;
        string[] sorting = [.. AppliedSorting];
        long loadVersion = ++_loadVersion;

        IsLoading = true;
        LoadError = null;
        LoadedPageNumber = pageNumber;
        LoadedPageSize = pageSize;
        LoadedFilter = filter;
        LoadedSorting = sorting;

        try
        {
            Result<TPage> result = await loadAsync(
                pageNumber,
                pageSize,
                filter,
                sorting,
                LifetimeToken);

            if (!IsCurrentLoad(loadVersion, pageNumber, pageSize, filter, sorting))
            {
                return;
            }

            if (result.IsFailure)
            {
                Page = null;
                LoadError = ApiErrorMessage.FromErrors(result.Errors);
                return;
            }

            Page = result.Value;
        }
        finally
        {
            if (loadVersion == _loadVersion)
            {
                IsLoading = false;
            }
        }
    }

    protected void ChangeSorting(string[] sorting)
    {
        navigation.NavigateTo(RouteUriBuilder.BuildPaged(
            listRoute, AppliedFilter, 1, CurrentPageSize, sorting));
    }

    protected void ChangePage(int pageNumber)
    {
        NavigateToList(AppliedFilter, pageNumber, CurrentPageSize);
    }

    protected void ChangePageSize(int pageSize)
    {
        NavigateToList(AppliedFilter, pageNumber: 1, pageSize);
    }

    protected void ApplyFilter()
    {
        ChangeFilter(FilterDraft);
    }

    protected void ResetFilter()
    {
        FilterDraft = new TFilter();
        ChangeFilter(FilterDraft);
    }

    protected void ChangeFilter(TFilter filter)
    {
        if (!FiltersEqual(filter, AppliedFilter))
        {
            NavigateToList(filter, pageNumber: 1, CurrentPageSize);
        }
    }

    protected void NavigateToList(TFilter filter, int pageNumber, int pageSize)
    {
        navigation.NavigateTo(RouteUriBuilder.BuildPaged(
            listRoute,
            filter,
            pageNumber,
            pageSize,
            AppliedSorting));
    }

    protected async Task OnItemRemovedAsync()
    {
        if (Page?.Items.Count == 1 && CurrentPageNumber > 1)
        {
            ChangePage(CurrentPageNumber - 1);
        }
        else
        {
            await LoadPageAsync();
        }
    }

    private bool MatchesCurrentRoute()
    {
        return LoadedPageNumber == CurrentPageNumber
            && LoadedPageSize == CurrentPageSize
            && FiltersEqual(LoadedFilter, AppliedFilter)
            && (LoadedSorting ?? []).SequenceEqual(AppliedSorting);
    }

    private bool IsCurrentLoad(
        long loadVersion,
        int pageNumber,
        int pageSize,
        TFilter filter,
        string[] sorting)
    {
        return loadVersion == _loadVersion
            && pageNumber == CurrentPageNumber
            && pageSize == CurrentPageSize
            && FiltersEqual(filter, AppliedFilter)
            && sorting.SequenceEqual(AppliedSorting);
    }

    private bool FiltersEqual(TFilter? left, TFilter right)
    {
        if (left is null)
        {
            return false;
        }

        return string.Equals(
            RouteUriBuilder.Build(listRoute, left),
            RouteUriBuilder.Build(listRoute, right),
            StringComparison.Ordinal);
    }
}
