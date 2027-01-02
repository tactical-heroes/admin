using MudBlazor;
using MudBlazor.Services;

namespace TacticalHeroes.Admin.Shared.ComponentTests.Ui.Inputs;

public sealed class EnumerationSelectTests : BunitContext
{
    public EnumerationSelectTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact(DisplayName = "GetDisplayName should map names to display names when items are provided")]
    public void GetDisplayName_Should_MapNamesToDisplayNames_When_ItemsAreProvided()
    {
        SelectOption<TestEnumeration>[] items =
        [
            new() { Id = TestEnumeration.Active, Name = "Активный" },
            new() { Id = TestEnumeration.Blocked, Name = "Заблокирован" },
        ];

        var component = Render<EnumerationSelect<TestEnumeration>>(parameters => parameters
            .Add(select => select.Items, items)
            .Add(select => select.Value, TestEnumeration.Blocked)
            .Add(select => select.ValueChanged, _ => { })
            .Add(select => select.Label, "Статус"));

        MudSelect<TestEnumeration?> select = component.FindComponent<MudSelect<TestEnumeration?>>().Instance;
        Func<TestEnumeration?, string?> toString = select.ToStringFunc
            ?? throw new InvalidOperationException("The display name formatter is not configured.");

        toString(TestEnumeration.Blocked).ShouldBe("Заблокирован");
        toString(TestEnumeration.Unknown).ShouldBe("Unknown");
        component.Find("input").GetAttribute("value").ShouldBe("Заблокирован");
        component.Render(parameters => parameters.Add(select => select.Value, TestEnumeration.Active));
        component.Find("input").GetAttribute("value").ShouldBe("Активный");
        component.FindComponents<MudSelectItem<TestEnumeration?>>()
            .Select(item => item.Instance.Value)
            .ShouldBe([TestEnumeration.Active, TestEnumeration.Blocked]);
    }

    private enum TestEnumeration
    {
        Active,
        Blocked,
        Unknown,
    }
}
