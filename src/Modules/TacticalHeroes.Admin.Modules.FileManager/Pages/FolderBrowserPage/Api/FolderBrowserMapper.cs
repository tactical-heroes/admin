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

    [MapProperty(
        nameof(GetFolderContentsResponse.Breadcrumbs),
        nameof(FolderContents.Breadcrumbs),
        SuppressNullMismatchDiagnostic = true)]
    [MapProperty(
        nameof(GetFolderContentsResponse.Contents),
        nameof(FolderContents.Contents),
        Use = nameof(ToContents),
        SuppressNullMismatchDiagnostic = true)]
    public static partial FolderContents ToPage(GetFolderContentsResponse response);
}
