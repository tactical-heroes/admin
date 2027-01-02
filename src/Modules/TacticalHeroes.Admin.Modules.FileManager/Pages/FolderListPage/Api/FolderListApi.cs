using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Api;

public sealed class FolderListApi(TacticalHeroesApiClient client)
{
    public async Task<Result<FolderListResult>> GetPageAsync(
        int pageNumber,
        int pageSize,
        FolderListFilter filter,
        string[] sorting,
        CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Folders.GetAsync(
                request =>
                {
                    request.QueryParameters.PageNumber = pageNumber;
                    request.QueryParameters.PageSize = pageSize;
                    request.QueryParameters.Fields = sorting;
                    request.QueryParameters.Search = filter.Search;
                    request.QueryParameters.AllowedFileTypes = filter.AllowedFileType is { } type ? [type] : [];
                    request.QueryParameters.UserId = filter.UserId;
                },
                cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(FolderListMapper.ToPage);
    }

    public Task<Result> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return client.Api.V1.Folders[id].DeleteAsync(
                cancellationToken: cancellationToken)
            .ToApiResultAsync(cancellationToken);
    }
}
