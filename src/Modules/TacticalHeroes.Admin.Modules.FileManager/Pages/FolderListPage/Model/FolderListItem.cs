using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

public sealed class FolderListItem
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? AllowedFileType { get; set; }

    public string AllowedFileTypeDisplayName { get; set; } = string.Empty;

    public Guid? ParentId { get; set; }

    public string? ParentName { get; set; }

    public List<FileManagerAction?> Actions { get; set; } = [];
}
