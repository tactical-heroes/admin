using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;

public sealed class FolderOptionsApi(TacticalHeroesApiClient client)
{
    public async Task<Result<PaginationResult<FolderSelectOption>>> SearchAsync(
        string? search,
        string allowedFileType,
        Guid? userId,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Folders.GetAsync(
                request =>
                {
                    request.QueryParameters.Search = search;
                    request.QueryParameters.AllowedFileType = allowedFileType;
                    request.QueryParameters.UserId = userId;
                    request.QueryParameters.PageNumber = pageNumber;
                    request.QueryParameters.PageSize = pageSize;
                },
                cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(FolderOptionsMapper.ToPage);
    }
}
