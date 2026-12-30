using MudBlazor;
using MudBlazor.Services;

namespace TacticalHeroes.Admin.Shared.ComponentTests.Ui.Inputs;

public sealed class AsyncSelectInputTests : BunitContext
{
    private IRenderedComponent<MudPopoverProvider> Popovers { get; }

    public AsyncSelectInputTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Popovers = Render<MudPopoverProvider>();
    }

    [Fact(DisplayName = "OnParametersSetAsync should preserve selection when identifier is a string")]
    public async Task OnParametersSetAsync_Should_PreserveSelection_When_IdentifierIsAString()
    {
        var component = Render<StringSelect>(parameters => parameters.Add(select => select.Value, "alpha"));

        await component.WaitForAssertionAsync(() =>
            component.FindComponent<MudAutocomplete<string>>().Find("input").GetAttribute("value").ShouldBe("Alpha"));

        component.Instance.Value.ShouldBe("alpha");
        component.Instance.SelectedOption!.Id.ShouldBe("alpha");
    }

    [Fact(DisplayName = "Render should hide creation link when create route is not configured")]
    public async Task Render_Should_HideCreationLink_When_CreateRouteIsNotConfigured()
    {
        var component = Render<StringSelect>();

        component.FindComponent<MudAutocomplete<string>>().Find("input").Input("missing");
        await Popovers.WaitForAssertionAsync(() => Popovers.Markup.ShouldContain("No options."));

        Popovers.FindAll("a").ShouldBeEmpty();
    }

    [Fact(DisplayName = "LoadAsync should keep the supplied name when the selected option is missing")]
    public void LoadAsync_Should_KeepSuppliedName_When_TheSelectedOptionIsMissing()
    {
        var component = Render<StringSelect>(parameters => parameters
            .Add(select => select.Value, "beta")
            .Add(select => select.SelectedName, "Beta"));

        component.Instance.SelectedOption.ShouldBeNull();
        component.Find("input").GetAttribute("value").ShouldBe("Beta");
    }

    [Fact(DisplayName = "SearchAsync should return identifiers when options are loaded")]
    public async Task SearchAsync_Should_ReturnIdentifiers_When_OptionsAreLoaded()
    {
        var component = Render<StringSelect>();
        var picker = component.FindComponent<MudAutocomplete<string>>().Instance;

        var options = await component.InvokeAsync(() => picker.SearchFunc!(null, Xunit.TestContext.Current.CancellationToken)!);

        options.ShouldBe(["alpha"]);
    }

    [Fact(DisplayName = "FindOption should replace the previous option when the value changes")]
    public void FindOption_Should_ReplacePreviousOption_When_TheValueChanges()
    {
        var component = Render<StringSelect>(parameters => parameters.Add(select => select.Value, "beta"));

        component.Render(parameters => parameters.Add(select => select.Value, "alpha"));

        component.Instance.SelectedOption!.Id.ShouldBe("alpha");
    }

    [Fact(DisplayName = "Matches should discard the previous selection when the identifier is unknown")]
    public async Task Matches_Should_DiscardPreviousSelection_When_TheIdentifierIsUnknown()
    {
        var component = Render<StringSelect>(parameters => parameters.Add(select => select.Value, "alpha"));
        var picker = component.FindComponent<MudAutocomplete<string>>().Instance;

        await component.InvokeAsync(() => picker.ValueChanged.InvokeAsync("other"));

        component.Instance.SelectedOption.ShouldBeNull();
    }

    [Fact(DisplayName = "GetName should ignore the supplied label when rendering another identifier")]
    public void GetName_Should_IgnoreSuppliedLabel_When_RenderingAnotherIdentifier()
    {
        var component = Render<StringSelect>(parameters => parameters
            .Add(select => select.Value, "beta")
            .Add(select => select.SelectedName, "Beta"));
        var picker = component.FindComponent<MudAutocomplete<string>>().Instance;

        picker.ToStringFunc!("other").ShouldBeEmpty();
    }

    [Fact(DisplayName = "SetValueAsync should notify the form when a known option is selected")]
    public async Task SetValueAsync_Should_NotifyForm_When_AKnownOptionIsSelected()
    {
        string? name = null;
        var component = Render<StringSelect>(parameters => parameters
            .Add(select => select.SelectedNameChanged, text => name = text));
        var picker = component.FindComponent<MudAutocomplete<string>>().Instance;
        await component.InvokeAsync(picker.OpenMenuAsync);

        await component.InvokeAsync(() => picker.ValueChanged.InvokeAsync("alpha"));

        name.ShouldBe("Alpha");
    }

    private sealed class StringSelect() : AsyncSelectOption<string, SelectOption<string>>(
        (search, _, _) => Task.FromResult(Result.Success<IReadOnlyList<SelectOption<string>>>(
            search is null ? [new() { Id = "alpha", Name = "Alpha" }] : [])),
        "Option",
        "No options.");
}
