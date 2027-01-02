using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Api;

[Mapper]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class FolderListMapper
{
    [MapperIgnoreSource(nameof(FolderListItemResponse.AdditionalData))]
    [MapProperty(nameof(FolderListItemResponse.Actions), nameof(FolderListItem.Actions),
        SuppressNullMismatchDiagnostic = true)]
    private static partial FolderListItem ToListItem(FolderListItemResponse response);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapNestedProperties(nameof(GetFoldersResponse.Page))]
    [MapProperty(
        [nameof(GetFoldersResponse.Page), nameof(PaginationResultOfFolderListItemResponse.Items)],
        [nameof(FolderListResult.Items)],
        SuppressNullMismatchDiagnostic = true)]
    [MapProperty(nameof(GetFoldersResponse.Actions), nameof(FolderListResult.Actions),
        SuppressNullMismatchDiagnostic = true)]
    public static partial FolderListResult ToPage(GetFoldersResponse response);
}
