using Microsoft.AspNetCore.Components;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Model;
using TacticalHeroes.Admin.Shared.Ui.Inputs;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

public sealed class OwnerSelect : OptionalAsyncSelectOption<Guid, OwnerSelectOption>
{
    private readonly OwnerOptionsApi _ownerOptionsApi;

    public OwnerSelect(OwnerOptionsApi ownerOptionsApi)
        : base("ID владельца", "Пользователи не найдены.")
    {
        _ownerOptionsApi = ownerOptionsApi;
        PreloadSelection = false;
        ShowId = true;
        MaxLength = 256;
        HelperText = "Поиск по имени пользователя от 3 символов";
    }

    [Parameter]
    public Guid? CurrentUserId { get; set; }

    protected override async Task<Result<IReadOnlyList<OwnerSelectOption>>> LoadOptionsAsync(
        string? search, int limit, CancellationToken cancellationToken)
    {
        var result = await _ownerOptionsApi.SearchAsync(search, limit, cancellationToken);
        return result.Map(options =>
            search is null && CurrentUserId is { } id && options.All(option => option.Id != id)
                ? [new() { Id = id, Name = "Я" }, .. options]
                : options);
    }
}
