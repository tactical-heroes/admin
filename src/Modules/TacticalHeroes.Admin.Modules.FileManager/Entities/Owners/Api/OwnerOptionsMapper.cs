using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Api;

[Mapper]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class OwnerOptionsMapper
{
    public static partial IReadOnlyList<OwnerSelectOption> ToOptions(List<UserSelectOptionResponse> response);

    [MapperIgnoreSource(nameof(UserSelectOptionResponse.AdditionalData))]
    private static partial OwnerSelectOption ToOption(UserSelectOptionResponse response);
}
