using System.Linq.Expressions;

using Microsoft.AspNetCore.Components;

using MudBlazor;

namespace TacticalHeroes.Admin.Shared.Ui.Inputs;

public partial class EnumerationSelect<TEnumeration>
    where TEnumeration : struct, Enum
{
    [Parameter, EditorRequired]
    public IReadOnlyCollection<SelectOption<TEnumeration>> Items { get; set; } = [];

    [Parameter]
    public TEnumeration? Value { get; set; }

    [Parameter]
    public EventCallback<TEnumeration?> ValueChanged { get; set; }

    [Parameter]
    public Expression<Func<TEnumeration?>>? For { get; set; }

    [Parameter, EditorRequired]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public Variant Variant { get; set; } = Variant.Outlined;

    [Parameter]
    public Margin Margin { get; set; } = Margin.None;

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool Error { get; set; }

    [Parameter]
    public string? ErrorText { get; set; }

    private string GetDisplayName(TEnumeration? value)
    {
        return value is { } selected
            ? Items.FirstOrDefault(item => item.Id.Equals(selected))?.Name ?? selected.ToString()
            : string.Empty;
    }
}
