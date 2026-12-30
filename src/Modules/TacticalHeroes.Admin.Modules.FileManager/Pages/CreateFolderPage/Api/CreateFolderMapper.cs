using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Api;

[Mapper]
internal static partial class CreateFolderMapper
{
    [MapperIgnoreSource(nameof(FolderFormModel.ParentName))]
    [MapperIgnoreTarget(nameof(CreateFolderRequest.AdditionalData))]
    public static partial CreateFolderRequest ToRequest(FolderFormModel folder);

    [MapperIgnore]
    public static Guid ToId(CreateFolderResponse response)
    {
        return response.Id!.Value;
    }
}
