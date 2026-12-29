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
    private static partial FolderListItem ToListItem(FolderListItemResponse response);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(
        nameof(PaginationResultOfFolderListItemResponse.Items),
        nameof(PaginationResult<FolderListItem>.Items),
        SuppressNullMismatchDiagnostic = true)]
    public static partial PaginationResult<FolderListItem> ToPage(
        PaginationResultOfFolderListItemResponse response);
}
