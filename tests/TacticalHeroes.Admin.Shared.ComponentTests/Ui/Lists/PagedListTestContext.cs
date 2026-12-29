using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace TacticalHeroes.Admin.Shared.ComponentTests.Ui.Lists;

public abstract class PagedListTestContext : BunitContext
{
    protected TestComponent CreateComponent()
    {
        return new TestComponent(
            Services.GetRequiredService<NavigationManager>());
    }

    protected static PaginationResult<TestItem> CreatePage(int pageNumber, int pageSize)
    {
        return new PaginationResult<TestItem>
        {
            Items = [new TestItem()],
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = 1,
            TotalPages = 1,
        };
    }

    protected sealed class TestComponent : MudPagedListComponentBase<TestItem, TestFilter>
    {
        private readonly NavigationManager _navigation;
        private readonly TestOperations _operations;

        public TestComponent(NavigationManager navigation)
            : this(new TestOperations(), navigation)
        {
        }

        private TestComponent(
            TestOperations operations,
            NavigationManager navigation)
            : base(
                operations.LoadAsync,
                "/items",
                navigation)
        {
            _navigation = navigation;
            _operations = operations;
        }

        public Func<
            int,
            int,
            TestFilter,
            string[],
            CancellationToken,
            Task<Result<PaginationResult<TestItem>>>> OnLoad
        {
            get => _operations.OnLoad;
            set => _operations.OnLoad = value;
        }

        public List<LoadRequest> LoadRequests => _operations.LoadRequests;

        public string? RouteEmail { get; private set; }

        public int? RouteMinimumAge { get; private set; }

        public string? Error => LoadError;

        public bool Loading => IsLoading;

        public int Pages => TotalPages;

        public long ItemsCount => TotalCount;

        public TestFilter DraftFilter => FilterDraft;

        public bool FilterIsActive => HasActiveFilter;

        public string CurrentUri => _navigation.Uri;

        protected override TestFilter AppliedFilter => new()
        {
            Email = RouteEmail,
            MinimumAge = RouteMinimumAge,
        };

        public Task SetRouteAsync(
            int? pageNumber,
            int? pageSize,
            TestFilter? filter = null,
            string[]? sorting = null)
        {
            Sort = sorting;
            PageNumber = pageNumber;
            PageSize = pageSize;
            RouteEmail = filter?.Email;
            RouteMinimumAge = filter?.MinimumAge;
            return base.OnParametersSetAsync();
        }

        public Task ReloadAsync()
        {
            return LoadPageAsync();
        }

        public void ApplyDraftFilter()
        {
            ApplyFilter();
        }

        public void ResetDraftFilter()
        {
            ResetFilter();
        }

        public Task NotifyItemRemovedAsync()
        {
            return OnItemRemovedAsync();
        }

        public new void ChangeSorting(string[] sorting)
        {
            base.ChangeSorting(sorting);
        }

        public new void ChangePage(int pageNumber)
        {
            base.ChangePage(pageNumber);
        }

        public new void ChangePageSize(int pageSize)
        {
            base.ChangePageSize(pageSize);
        }

        public new void NavigateToList(TestFilter filter, int pageNumber, int pageSize)
        {
            base.NavigateToList(filter, pageNumber, pageSize);
        }
    }

    protected sealed class TestOperations
    {
        public Func<
            int,
            int,
            TestFilter,
            string[],
            CancellationToken,
            Task<Result<PaginationResult<TestItem>>>>
            OnLoad
        { get; set; } =
                SuccessfulLoadAsync;

        public List<LoadRequest> LoadRequests { get; } = [];

        public Task<Result<PaginationResult<TestItem>>> LoadAsync(
            int pageNumber,
            int pageSize,
            TestFilter filter,
            string[] sorting,
            CancellationToken cancellationToken)
        {
            LoadRequests.Add(new LoadRequest(pageNumber, pageSize, filter, sorting));
            return OnLoad(pageNumber, pageSize, filter, sorting, cancellationToken);
        }

        public static Task<Result<PaginationResult<TestItem>>> SuccessfulLoadAsync(
            int pageNumber,
            int pageSize,
            TestFilter filter,
            string[] sorting,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Success(CreatePage(pageNumber, pageSize)));
        }
    }

    protected sealed class TestItem
    {
    }

    protected sealed class TestFilter
    {
        public string? Email { get; set; }

        public int? MinimumAge { get; set; }
    }

    protected sealed record LoadRequest(
        int PageNumber,
        int PageSize,
        TestFilter Filter,
        string[] Sorting);
}
