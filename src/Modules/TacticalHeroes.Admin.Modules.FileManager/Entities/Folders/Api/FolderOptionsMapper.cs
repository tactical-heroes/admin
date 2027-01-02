using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;

[Mapper]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class FolderOptionsMapper
{
    public static partial IReadOnlyList<FolderSelectOption> ToOptions(List<FolderSelectOptionResponse> response);

    [MapperIgnoreSource(nameof(FolderSelectOptionResponse.AdditionalData))]
    private static partial FolderSelectOption ToOption(FolderSelectOptionResponse response);
}
