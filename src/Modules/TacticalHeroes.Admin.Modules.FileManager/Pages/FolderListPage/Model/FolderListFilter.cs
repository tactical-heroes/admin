namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

public sealed class FolderListFilter
{
    public string? Search { get; set; }

    public string? AllowedFileType { get; set; }

    public Guid? UserId { get; set; }
}
