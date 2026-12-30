using Microsoft.AspNetCore.Components;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Shared.Ui.Inputs;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Ui;

public sealed class FolderSelect(FolderOptionsApi api)
    : AsyncSelectOption<Guid?, FolderSelectOption>(
        "Родительская папка",
        "Папки не найдены.",
        preloadSelection: false,
        maxLength: 255)
{
    [Parameter, EditorRequired]
    public FileType? AllowedFileType { get; set; }

    [Parameter]
    public Guid? UserId { get; set; }

    [Parameter]
    public Guid? ExcludedId { get; set; }

    protected override async Task<Result<IReadOnlyList<FolderSelectOption>>> LoadOptionsAsync(
        string? search,
        int limit,
        CancellationToken cancellationToken)
    {
        var result = await api.SearchAsync(search, limit, AllowedFileType, UserId, cancellationToken);
        return result.Map(IReadOnlyList<FolderSelectOption> (options) =>
            [.. options.Where(option => option.Id != ExcludedId)]);
    }
}
