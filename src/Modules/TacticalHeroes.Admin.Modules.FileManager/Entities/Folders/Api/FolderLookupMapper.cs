using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;

[Mapper]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class FolderLookupMapper
{
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(
        nameof(PaginationResultOfFolderListItemResponse.Items),
        nameof(PaginationResult<FolderOption>.Items),
        SuppressNullMismatchDiagnostic = true)]
    public static partial PaginationResult<FolderOption> ToParents(PaginationResultOfFolderListItemResponse response);

    private static FolderOption ToParent(FolderListItemResponse folder) => new()
    {
        Id = folder.Id!.Value,
        Name = folder.ParentName is null ? folder.Name! : $"{folder.ParentName} / {folder.Name}",
    };

    [MapperIgnore]
    public static IReadOnlyList<FolderOption> ToOwners(PaginationResultOfUserListItemResponse response) =>
        [.. (response.Items ?? []).Select(ToOwner)];

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(nameof(UserListItemResponse.Email), nameof(FolderOption.Name))]
    private static partial FolderOption ToOwner(UserListItemResponse response);

    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapProperty(nameof(GetUserDetailsResponse.Email), nameof(FolderOption.Name))]
    public static partial FolderOption ToOwner(GetUserDetailsResponse response);
}
