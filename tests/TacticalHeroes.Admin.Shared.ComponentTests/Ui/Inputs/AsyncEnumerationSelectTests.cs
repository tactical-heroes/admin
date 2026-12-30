using Microsoft.Extensions.DependencyInjection;

using MudBlazor;
using MudBlazor.Services;

namespace TacticalHeroes.Admin.Shared.ComponentTests.Ui.Inputs;

public sealed class AsyncEnumerationSelectTests : BunitContext
{
    private readonly TestEnumerationProvider _provider = new();

    public AsyncEnumerationSelectTests()
    {
        Services.AddMudServices();
        Services.AddScoped<IEnumerationProvider<TestEnumeration>>(_ => _provider);
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact(DisplayName = "ApplyDefaultValueAsync should select first item when default is enabled")]
    public void ApplyDefaultValueAsync_Should_SelectFirstItem_When_DefaultIsEnabled()
    {
        TestEnumeration? selectedItem = null;

        var component = Render<AsyncEnumerationSelect<TestEnumeration>>(
            parameters => parameters
                .Add(select => select.Label, "Статус")
                .Add(select => select.UseFirstAsDefault, true)
                .Add(select => select.ValueChanged, value => selectedItem = value));

        component.WaitForAssertion(() =>
        {
            selectedItem.ShouldBe(TestEnumeration.Active);
            component.FindComponents<MudSelectItem<TestEnumeration?>>()
                .Select(item => item.Instance.Value)
                .ShouldBe([TestEnumeration.Active, TestEnumeration.Blocked]);
        });
    }

    [Fact(DisplayName = "OnInitializedAsync should load items when component is rendered")]
    public void OnInitializedAsync_Should_LoadItems_When_ComponentIsRendered()
    {
        var component = Render<AsyncEnumerationSelect<TestEnumeration>>(
            parameters => parameters
                .Add(select => select.Label, "Статус")
                .Add(select => select.Value, TestEnumeration.Blocked));

        component.WaitForAssertion(() =>
        {
            _provider.RequestCount.ShouldBe(1);
            component.FindComponents<MudSelectItem<TestEnumeration?>>()
                .Select(item => item.Instance.Value)
                .ShouldBe([TestEnumeration.Active, TestEnumeration.Blocked]);
            component.Instance.Value.ShouldBe(TestEnumeration.Blocked);
            component.Find("input").GetAttribute("value").ShouldBe("Blocked");
        });
    }

    [Fact(DisplayName = "LoadAsync should retry when first request fails")]
    public void LoadAsync_Should_Retry_When_FirstRequestFails()
    {
        _provider.FailNextRequest = true;
        var component = Render<AsyncEnumerationSelect<TestEnumeration>>(
            parameters => parameters
                .Add(select => select.Label, "Статус"));

        component.WaitForAssertion(() =>
            component.Markup.ShouldContain("Повторить"));

        component.FindAll("button")
            .Single(button => button.TextContent.Contains(
                "Повторить",
                StringComparison.Ordinal))
            .Click();

        component.WaitForAssertion(() =>
        {
            _provider.RequestCount.ShouldBe(2);
            component.FindComponents<MudSelectItem<TestEnumeration?>>().Count.ShouldBe(2);
        });
    }

    private sealed class TestEnumerationProvider
        : IEnumerationProvider<TestEnumeration>
    {
        public bool FailNextRequest { get; set; }

        public int RequestCount { get; private set; }

        public Task<Result<IReadOnlyList<SelectOption<TestEnumeration>>>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            RequestCount++;

            if (FailNextRequest)
            {
                FailNextRequest = false;
                return Task.FromResult(
                    Result.Failure<IReadOnlyList<SelectOption<TestEnumeration>>>(
                        Error.Failure("Items cannot be loaded.")));
            }

            IReadOnlyList<SelectOption<TestEnumeration>> items =
            [
                new() { Id = TestEnumeration.Active, Name = "Active" },
                new() { Id = TestEnumeration.Blocked, Name = "Blocked" },
            ];

            return Task.FromResult(Result.Success(items));
        }
    }

    private enum TestEnumeration
    {
        Active,
        Blocked,
    }
}
