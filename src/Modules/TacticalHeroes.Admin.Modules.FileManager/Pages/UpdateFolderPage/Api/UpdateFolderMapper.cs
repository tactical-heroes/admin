using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Api.Mapping;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Api;

[Mapper]
[UseStaticMapper(typeof(RequiredValueMapper))]
internal static partial class UpdateFolderMapper
{
    [MapperIgnoreSource(nameof(GetFolderDetailsResponse.AdditionalData))]
    [MapperIgnoreSource(nameof(GetFolderDetailsResponse.Id))]
    [MapperIgnoreSource(nameof(GetFolderDetailsResponse.AllowedFileTypeDisplayName))]
    public static partial UpdateFolderFormModel ToForm(GetFolderDetailsResponse response);

    [MapperIgnoreSource(nameof(UpdateFolderFormModel.ParentName))]
    [MapperIgnoreTarget(nameof(UpdateFolderRequest.AdditionalData))]
    public static partial UpdateFolderRequest ToRequest(UpdateFolderFormModel folder);
}
