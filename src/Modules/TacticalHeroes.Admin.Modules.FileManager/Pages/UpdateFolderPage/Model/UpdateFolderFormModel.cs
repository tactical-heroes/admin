namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;

public sealed class UpdateFolderFormModel
{
    public string Name { get; set; } = string.Empty;

    public string AllowedFileType { get; set; } = string.Empty;

    public Guid? UserId { get; set; }

    public Guid? ParentId { get; set; }

    public string? ParentName { get; set; }
}
