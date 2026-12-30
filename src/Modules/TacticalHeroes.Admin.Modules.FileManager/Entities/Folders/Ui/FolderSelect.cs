using Microsoft.AspNetCore.Components;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Shared.Ui.Inputs;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Ui;

public sealed class FolderSelect : OptionalAsyncSelectOption<Guid, FolderSelectOption>
{
    private readonly FolderOptionsApi _folderOptionsApi;

    public FolderSelect(FolderOptionsApi folderOptionsApi)
        : base("Родительская папка", "Папки не найдены.")
    {
        _folderOptionsApi = folderOptionsApi;
        PreloadSelection = false;
        MaxLength = 255;
    }

    [Parameter, EditorRequired]
    public string AllowedFileType { get; set; } = string.Empty;

    [Parameter]
    public Guid? UserId { get; set; }

    [Parameter]
    public Guid? ExcludedId { get; set; }

    protected override async Task<Result<IReadOnlyList<FolderSelectOption>>> LoadOptionsAsync(
        string? search, int limit, CancellationToken cancellationToken)
    {
        var result = await _folderOptionsApi.SearchAsync(search, limit, AllowedFileType, UserId, cancellationToken);
        return result.Map(IReadOnlyList<FolderSelectOption> (options) =>
            [.. options.Where(option => option.Id != ExcludedId)]);
    }
}
