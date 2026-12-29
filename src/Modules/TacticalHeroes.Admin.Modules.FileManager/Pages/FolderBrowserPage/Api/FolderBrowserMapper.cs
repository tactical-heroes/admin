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

    [MapNestedProperties(nameof(GetFolderContentsResponse.Contents))]
    [MapProperty(
        nameof(GetFolderContentsResponse.Breadcrumbs),
        nameof(FolderContents.Breadcrumbs),
        SuppressNullMismatchDiagnostic = true)]
    [MapProperty(
        "Contents.Items",
        nameof(FolderContents.Items),
        SuppressNullMismatchDiagnostic = true)]
    public static partial FolderContents ToPage(GetFolderContentsResponse response);
}
