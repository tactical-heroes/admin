using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Api;

[Mapper]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class UpdateFolderMapper
{
    [MapperIgnoreSource(nameof(GetFolderDetailsResponse.AdditionalData))]
    [MapperIgnoreSource(nameof(GetFolderDetailsResponse.Id))]
    public static partial FolderFormModel ToForm(GetFolderDetailsResponse response);

    [MapperIgnoreSource(nameof(FolderFormModel.ParentName))]
    [MapperIgnoreTarget(nameof(UpdateFolderRequest.AdditionalData))]
    public static partial UpdateFolderRequest ToRequest(FolderFormModel folder);
}
