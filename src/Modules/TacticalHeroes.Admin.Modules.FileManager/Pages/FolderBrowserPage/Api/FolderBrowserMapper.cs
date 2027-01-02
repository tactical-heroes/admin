using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Api;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class FolderBrowserMapper
{
    private static partial FolderItem ToItem(FolderContentItemResponse response);

    private static partial FolderBreadcrumb ToBreadcrumb(FolderBreadcrumbResponse response);

    [MapProperty(
        nameof(PaginationResultOfFolderContentItemResponse.Items),
        nameof(PaginationResult<FolderItem>.Items),
        SuppressNullMismatchDiagnostic = true)]
    private static partial PaginationResult<FolderItem> ToContents(
        PaginationResultOfFolderContentItemResponse response);

    public static Result<FolderContents> ToPage(GetFolderContentsResponse response)
    {
        if (response.Breadcrumbs is null || response.Contents?.Items is null)
        {
            return Result.Failure<FolderContents>(Error.Unexpected("API вернул неполные данные папки."));
        }

        return Result.Success(new FolderContents
        {
            Breadcrumbs = [.. response.Breadcrumbs.Select(ToBreadcrumb)],
            Contents = ToContents(response.Contents),
        });
    }
}
