using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;

[Mapper]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class FolderOptionsMapper
{
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(
        nameof(PaginationResultOfFolderListItemResponse.Items),
        nameof(PaginationResult<FolderSelectOption>.Items),
        SuppressNullMismatchDiagnostic = true)]
    public static partial PaginationResult<FolderSelectOption> ToPage(PaginationResultOfFolderListItemResponse response);

    private static FolderSelectOption ToOption(FolderListItemResponse folder) => new()
    {
        Id = folder.Id!.Value,
        Name = folder.ParentName is null ? folder.Name! : $"{folder.ParentName} / {folder.Name}",
    };
}
