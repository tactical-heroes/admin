using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.FileTypes.Api;

public sealed class FileTypesApi(TacticalHeroesApiClient client)
{
    public async Task<Result<IReadOnlyList<SelectOption<string>>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Files.Types.GetAsync(cancellationToken: cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(IReadOnlyList<SelectOption<string>> (types) =>
            [.. types.Where(type => !string.IsNullOrWhiteSpace(type.Name))
                .Select(type => new SelectOption<string> { Id = type.Name!, Name = type.DisplayName ?? type.Name! })]);
    }
}
