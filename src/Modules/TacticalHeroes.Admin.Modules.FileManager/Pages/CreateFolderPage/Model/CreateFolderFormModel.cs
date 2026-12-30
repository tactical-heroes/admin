using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Model;

public sealed class CreateFolderFormModel
{
    public string Name { get; set; } = string.Empty;

    public FileType? AllowedFileType { get; set; }

    public Guid? UserId { get; set; }

    public Guid? ParentId { get; set; }

    public string? ParentName { get; set; }
}
