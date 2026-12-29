using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Api;

public sealed class UpdateFolderApi(TacticalHeroesApiClient client)
{
    public async Task<Result<UpdateFolderFormModel>> GetAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Folders[id].GetAsync(
                cancellationToken: cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(UpdateFolderMapper.ToForm);
    }

    public async Task<Result<Guid>> UpdateAsync(
        Guid id,
        UpdateFolderFormModel folder,
        CancellationToken cancellationToken)
    {
        var request = UpdateFolderMapper.ToRequest(folder);

        Result result = await client.Api.V1.Folders[id].PutAsync(
                request,
                cancellationToken: cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(() => id);
    }
}
