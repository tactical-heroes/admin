using TacticalHeroes.Admin.Modules.Compendium.Entities.Factions.Api;
using TacticalHeroes.Admin.Modules.Compendium.Entities.Factions.Model;
using TacticalHeroes.Admin.Shared.Ui.Inputs;

namespace TacticalHeroes.Admin.Modules.Compendium.Entities.Factions.Ui;

public sealed class FactionSelect(FactionOptionsApi api)
    : AsyncSelectOption<Guid, FactionSelectOption>(
        "Фракция",
        "Фракции не найдены.",
        CompendiumRoutes.CreateFaction,
        "Создать фракцию")
{
    protected override Task<Result<IReadOnlyList<FactionSelectOption>>> LoadOptionsAsync(
        string? search,
        int limit,
        CancellationToken cancellationToken) =>
        api.SearchAsync(search, limit, cancellationToken);
}
