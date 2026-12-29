using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Api;

public sealed class FolderBrowserApi(TacticalHeroesApiClient client)
{
    public async Task<Result<FolderContents>> GetPageAsync(
        int pageNumber,
        int pageSize,
        FolderFilter filter,
        string[] sorting,
        CancellationToken cancellationToken)
    {
        if (filter.FolderId == Guid.Empty)
        {
            return Result.Failure<FolderContents>(Error.Validation("Некорректный адрес папки."));
        }

        var result = await client.Api.V1.Folders.Contents.GetAsync(
                request =>
                {
                    request.QueryParameters.FolderId = filter.FolderId;
                    request.QueryParameters.PageNumber = pageNumber;
                    request.QueryParameters.PageSize = pageSize;
                    request.QueryParameters.Fields = sorting;
                },
                cancellationToken)
            .ToApiResultAsync(cancellationToken);

        if (result.IsFailure && result.FirstError.Type == ErrorType.NotFound)
        {
            return Result.Failure<FolderContents>(Error.NotFound("Папка не найдена или недоступна."));
        }

        return result.Bind(FolderBrowserMapper.ToPage);
    }
}
