namespace TacticalHeroes.Admin.Shared.ComponentTests.Ui.Lists;

public sealed class MudPagedListComponentBaseTests : PagedListTestContext
{
    [Fact(DisplayName = "OnItemRemovedAsync should navigate back when last item is removed")]
    public async Task OnItemRemovedAsync_Should_NavigateBack_When_LastItemIsRemoved()
    {
        TestComponent component = CreateComponent();
        await component.SetRouteAsync(2, 25);

        await component.NotifyItemRemovedAsync();

        component.CurrentUri.ShouldEndWith("/items?pageSize=25");
    }

    [Fact(DisplayName = "Totals should be zero when page is unavailable")]
    public void Totals_Should_BeZero_When_PageIsUnavailable()
    {
        TestComponent component = CreateComponent();

        component.Pages.ShouldBe(0);
        component.ItemsCount.ShouldBe(0);
    }

    [Fact(DisplayName = "OnItemRemovedAsync should reload when page still contains items")]
    public async Task OnItemRemovedAsync_Should_Reload_When_PageStillContainsItems()
    {
        TestComponent component = CreateComponent();
        component.OnLoad = (pageNumber, pageSize, _, _, _) => Task.FromResult(
            Result.Success(new PaginationResult<TestItem>
            {
                Items = [new TestItem(), new TestItem()],
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = 2,
                TotalPages = 1,
            }));

        await component.SetRouteAsync(1, 10);
        await component.NotifyItemRemovedAsync();

        component.LoadRequests.Count.ShouldBe(2);
    }
}
