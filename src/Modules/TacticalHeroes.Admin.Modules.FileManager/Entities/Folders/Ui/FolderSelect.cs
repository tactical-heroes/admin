using Microsoft.AspNetCore.Components;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Api;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Shared.Ui.Inputs;

namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Ui;

public sealed class FolderSelect : AsyncSelectOption<Guid, Guid?, FolderSelectOption>
{
    public FolderSelect(FolderOptionsApi folderOptionsApi)
        : base(static id => id, "Родительская папка", "Папки не найдены.")
    {
        PreloadSelection = false;
        MaxLength = 255;
        LoadOptionsAsync = async (search, limit, cancellationToken) =>
        {
            var result = await folderOptionsApi.SearchAsync(search, limit, AllowedFileType, UserId, cancellationToken);
            return result.Map(IReadOnlyList<FolderSelectOption> (options) =>
                [.. options.Where(option => option.Id != ExcludedId)]);
        };
    }

    [Parameter, EditorRequired]
    public string AllowedFileType { get; set; } = string.Empty;

    [Parameter]
    public Guid? UserId { get; set; }

    [Parameter]
    public Guid? ExcludedId { get; set; }
}
