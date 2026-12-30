using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;

public sealed class FolderOptionsApi(TacticalHeroesApiClient client)
{
    public async Task<Result<IReadOnlyList<FolderSelectOption>>> SearchAsync(
        string? search,
        int limit,
        FileType? allowedFileType,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Folders.SelectOptions.GetAsync(
                request =>
                {
                    request.QueryParameters.Search = search;
                    request.QueryParameters.Limit = limit;
                    request.QueryParameters.AllowedFileType = allowedFileType;
                    request.QueryParameters.UserId = userId;
                },
                cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(FolderOptionsMapper.ToOptions);
    }
}
