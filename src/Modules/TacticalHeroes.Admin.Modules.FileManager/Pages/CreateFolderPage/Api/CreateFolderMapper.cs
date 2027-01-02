using Riok.Mapperly.Abstractions;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Api;

[Mapper]
internal static partial class CreateFolderMapper
{
    [MapperIgnoreSource(nameof(CreateFolderFormModel.ParentName))]
    [MapperIgnoreTarget(nameof(CreateFolderRequest.AdditionalData))]
    public static partial CreateFolderRequest ToRequest(CreateFolderFormModel folder);

    [MapperIgnore]
    public static Guid ToId(CreateFolderResponse response)
    {
        return response.Id!.Value;
    }
}
