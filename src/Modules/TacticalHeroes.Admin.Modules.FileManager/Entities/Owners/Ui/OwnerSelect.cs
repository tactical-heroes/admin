using Microsoft.AspNetCore.Components;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Model;
using TacticalHeroes.Admin.Shared.Ui.Inputs;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

public sealed class OwnerSelect : AsyncSelectOption<Guid?, OwnerSelectOption>
{
    private readonly OwnerOptionsApi _api;

    public OwnerSelect(OwnerOptionsApi api)
        : base("ID владельца", "Пользователи не найдены.", preloadSelection: false, maxLength: 256)
    {
        _api = api;
        HelperText = "Поиск по имени пользователя от 3 символов";
        AutocompleteAttributes = new Dictionary<string, object>
        {
            [nameof(MudAutocomplete<Guid?>.ItemTemplate)] =
                new RenderFragment<Guid?>(id => builder => builder.AddContent(0, base.GetName(id)))
        };
    }

    [Parameter]
    public Guid? CurrentUserId { get; set; }

    protected override async Task<Result<IReadOnlyList<OwnerSelectOption>>> LoadOptionsAsync(
        string? search,
        int limit,
        CancellationToken cancellationToken)
    {
        var result = await _api.SearchAsync(search, limit, cancellationToken);
        return result.Map(options =>
            search is null && CurrentUserId is { } id && options.All(option => option.Id != id)
                ? [new() { Id = id, Name = "Я" }, .. options]
                : options);
    }

    protected override string GetName(Guid? id) => id?.ToString() ?? string.Empty;
}
