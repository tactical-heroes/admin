using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Api;

public sealed class CreateFolderApi(TacticalHeroesApiClient client)
{
    public async Task<Result<Guid>> CreateAsync(
        CreateFolderFormModel folder,
        CancellationToken cancellationToken)
    {
        var request = CreateFolderMapper.ToRequest(folder);
        var result = await client.Api.V1.Folders.PostAsync(
                request,
                cancellationToken: cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(CreateFolderMapper.ToId);
    }
}
