namespace TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

public sealed class FolderFormModel
{
    public string Name { get; set; } = string.Empty;

    public string AllowedFileType { get; set; } = string.Empty;

    public Guid? UserId { get; set; }

    public Guid? ParentId { get; set; }

    public string? ParentName { get; set; }
}
