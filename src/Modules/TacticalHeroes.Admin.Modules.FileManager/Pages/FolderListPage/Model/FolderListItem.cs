namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

public sealed class FolderListItem
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string AllowedFileType { get; set; } = string.Empty;

    public Guid? ParentId { get; set; }

    public string? ParentName { get; set; }
}
