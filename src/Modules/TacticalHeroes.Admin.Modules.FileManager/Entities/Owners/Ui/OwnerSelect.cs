using Microsoft.AspNetCore.Components;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Model;
using TacticalHeroes.Admin.Shared.Ui.Inputs;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

public sealed class OwnerSelect : AsyncSelectOption<Guid?, OwnerSelectOption>
{
    public OwnerSelect(OwnerOptionsApi ownerOptionsApi)
        : base(static option => (option.Id, option.Name), "ID владельца", "Пользователи не найдены.")
    {
        PreloadSelection = false;
        ShowId = true;
        MaxLength = 256;
        HelperText = "Поиск по имени пользователя от 3 символов";
        LoadOptionsAsync = async (search, limit, cancellationToken) =>
        {
            var result = await ownerOptionsApi.SearchAsync(search, limit, cancellationToken);
            return result.Map(options =>
                search is null && CurrentUserId is { } id && options.All(option => option.Id != id)
                    ? [new() { Id = id, Name = "Я" }, .. options]
                    : options);
        };
    }

    [Parameter]
    public Guid? CurrentUserId { get; set; }
}
