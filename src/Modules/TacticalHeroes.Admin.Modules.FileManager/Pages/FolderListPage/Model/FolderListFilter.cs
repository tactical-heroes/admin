using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

public sealed class FolderListFilter
{
    public string? Search { get; set; }

    public FileType? AllowedFileType { get; set; }

    public Guid? UserId { get; set; }
}
