using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Api;

public sealed class OwnerOptionsApi(TacticalHeroesApiClient client)
{
    public async Task<Result<IReadOnlyList<OwnerSelectOption>>> SearchAsync(
        string? search,
        int limit,
        CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Users.SelectOptions.GetAsync(
                request =>
                {
                    request.QueryParameters.Search = search;
                    request.QueryParameters.Limit = limit;
                },
                cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(OwnerOptionsMapper.ToOptions);
    }
}
