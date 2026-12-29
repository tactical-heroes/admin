using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Api;

[Mapper]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class OwnerOptionsMapper
{
    [MapperIgnore]
    public static IReadOnlyList<OwnerSelectOption> ToOptions(PaginationResultOfUserListItemResponse response) =>
        [.. (response.Items ?? []).Select(ToOption)];

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(nameof(UserListItemResponse.Email), nameof(OwnerSelectOption.Name))]
    private static partial OwnerSelectOption ToOption(UserListItemResponse response);
}
