using TacticalHeroes.Admin.Api.Errors;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;

public sealed class FolderLookupApi(TacticalHeroesApiClient client)
{
    public async Task<Result<PaginationResult<FolderOption>>> GetParentsAsync(
        string type, Guid? userId, string? search, int page, CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Folders.GetAsync(
                request =>
                {
                    request.QueryParameters.AllowedFileType = type;
                    request.QueryParameters.UserId = userId;
                    request.QueryParameters.Search = search;
                    request.QueryParameters.PageNumber = page;
                    request.QueryParameters.PageSize = 25;
                },
                cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(FolderLookupMapper.ToParents);
    }

    public async Task<Result<IReadOnlyList<FolderOption>>> GetOwnersAsync(
        string? email, CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Users.GetAsync(
                request =>
                {
                    request.QueryParameters.Email = email;
                    request.QueryParameters.PageSize = 25;
                },
                cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(FolderLookupMapper.ToOwners);
    }

    public async Task<Result<FolderOption>> GetOwnerAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await client.Api.V1.Users[id].GetAsync(cancellationToken: cancellationToken)
            .ToApiResultAsync(cancellationToken);

        return result.Map(FolderLookupMapper.ToOwner);
    }
}
