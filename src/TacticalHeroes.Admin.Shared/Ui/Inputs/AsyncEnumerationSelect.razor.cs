using System.Linq.Expressions;

using Microsoft.AspNetCore.Components;

using MudBlazor;

namespace TacticalHeroes.Admin.Shared.Ui.Inputs;

public partial class AsyncEnumerationSelect<TEnumeration>(
    IEnumerationProvider<TEnumeration> provider)
    : CancelableComponentBase
    where TEnumeration : struct, Enum
{
    [PersistentState(AllowUpdates = true)]
    public List<SelectOption<TEnumeration>>? Items { get; set; }

    [PersistentState(AllowUpdates = true)]
    public string? LoadError { get; set; }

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

    [Parameter]
    public bool UseFirstAsDefault { get; set; }

    protected bool IsLoading { get; private set; }

    protected IReadOnlyCollection<SelectOption<TEnumeration>> EnumerationItems => Items ?? [];

    protected override async Task OnInitializedAsync()
    {
        if (Items is not null)
        {
            await ApplyDefaultValueAsync();
            return;
        }

        await LoadAsync();
    }

    protected async Task LoadAsync()
    {
        IsLoading = true;
        LoadError = null;

        try
        {
            Result<IReadOnlyList<SelectOption<TEnumeration>>> result =
                await provider.GetAllAsync(LifetimeToken);

            if (result.IsFailure)
            {
                Items = null;
                LoadError = ApiErrorMessage.FromErrors(result.Errors);
                return;
            }

            Items = [.. result.Value];
            await ApplyDefaultValueAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ApplyDefaultValueAsync()
    {
        if (!UseFirstAsDefault ||
            Value.HasValue ||
            Items?.FirstOrDefault() is not { } defaultItem)
        {
            return;
        }

        await ValueChanged.InvokeAsync(defaultItem.Id);
    }
}
