using MudBlazor;
using MudBlazor.Services;

namespace TacticalHeroes.Admin.Shared.ComponentTests.Ui.Inputs;

public sealed class OptionalAsyncSelectOptionTests : BunitContext
{
    public OptionalAsyncSelectOptionTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Render<MudPopoverProvider>();
    }

    [Fact(DisplayName = "GetOptionName should show the option label when the default identifier is selected")]
    public void GetOptionName_Should_ShowOptionLabel_When_TheDefaultIdentifierIsSelected()
    {
        var component = Render<NullableSelect>(parameters => parameters.Add(select => select.Value, Guid.Empty));

        Guid id = component.Instance.SelectedOption!.Id;

        id.ShouldBe(Guid.Empty);
        component.Find("input").GetAttribute("value").ShouldBe("Default");
    }

    [Fact(DisplayName = "GetOptionId should distinguish null from a default identifier when nullable selection is cleared")]
    public async Task GetOptionId_Should_DistinguishNullFromDefaultIdentifier_When_NullableSelectionIsCleared()
    {
        Guid? value = Guid.Empty;
        string? name = "Default";
        var component = Render<NullableSelect>(parameters => parameters
            .Add(select => select.Value, value)
            .Add(select => select.ValueChanged, id => value = id)
            .Add(select => select.SelectedName, name)
            .Add(select => select.SelectedNameChanged, text => name = text));
        var picker = component.FindComponent<MudAutocomplete<Guid?>>().Instance;

        await component.InvokeAsync(picker.ClearAsync);

        value.ShouldBeNull();
        name.ShouldBeNull();
        component.Instance.SelectedOption.ShouldBeNull();
        picker.ToStringFunc!(null).ShouldBeEmpty();
    }

    [Fact(DisplayName = "GetOptionId should return the selected identifier when choosing from an empty field")]
    public async Task GetOptionId_Should_ReturnSelectedIdentifier_When_ChoosingFromAnEmptyField()
    {
        Guid? value = null;
        string? name = null;
        var component = Render<NullableSelect>(parameters => parameters
            .Add(select => select.ValueChanged, id => value = id)
            .Add(select => select.SelectedNameChanged, text => name = text));
        var picker = component.FindComponent<MudAutocomplete<Guid?>>().Instance;
        await component.InvokeAsync(picker.OpenMenuAsync);

        await component.InvokeAsync(() => picker.ValueChanged.InvokeAsync(Guid.Empty));

        value.ShouldBe(Guid.Empty);
        name.ShouldBe("Default");
        component.Instance.SelectedOption!.Id.ShouldBe(Guid.Empty);
    }

    private sealed class NullableSelect() : OptionalAsyncSelectOption<Guid, SelectOption<Guid>>("Option", "No options.")
    {
        protected override Task<Result<IReadOnlyList<SelectOption<Guid>>>> LoadOptionsAsync(
            string? search, int limit, CancellationToken cancellationToken) =>
            Task.FromResult(Result.Success<IReadOnlyList<SelectOption<Guid>>>(
                [new() { Id = Guid.Empty, Name = "Default" }]));
    }
}
