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
    [MapProperty(nameof(GetFolderDetailsResponse.AllowedFileType), nameof(UpdateFolderFormModel.OriginalAllowedFileType))]
    [MapProperty(nameof(GetFolderDetailsResponse.UserId), nameof(UpdateFolderFormModel.OriginalUserId))]
    [MapProperty(nameof(GetFolderDetailsResponse.Actions), nameof(UpdateFolderFormModel.Actions),
        SuppressNullMismatchDiagnostic = true)]
    public static partial UpdateFolderFormModel ToForm(GetFolderDetailsResponse response);

    [MapperIgnoreSource(nameof(UpdateFolderFormModel.ParentName))]
    [MapperIgnoreSource(nameof(UpdateFolderFormModel.OriginalAllowedFileType))]
    [MapperIgnoreSource(nameof(UpdateFolderFormModel.OriginalUserId))]
    [MapperIgnoreSource(nameof(UpdateFolderFormModel.Actions))]
    [MapperIgnoreTarget(nameof(UpdateFolderRequest.AdditionalData))]
    public static partial UpdateFolderRequest ToRequest(UpdateFolderFormModel folder);
}
