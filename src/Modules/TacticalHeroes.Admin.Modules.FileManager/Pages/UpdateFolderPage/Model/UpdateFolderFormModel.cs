using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;

public sealed class UpdateFolderFormModel
{
    public string Name { get; set; } = string.Empty;

    public string? AllowedFileType { get; set; }

    public Guid? UserId { get; set; }

    public Guid? ParentId { get; set; }

    public string? ParentName { get; set; }

    public string? OriginalAllowedFileType { get; set; }

    public Guid? OriginalUserId { get; set; }

    public List<FileManagerAction?> Actions { get; set; } = [];

    public void ChangeType(string? type)
    {
        if (AllowedFileType != type)
        {
            AllowedFileType = type;
            UserId = type == OriginalAllowedFileType ? OriginalUserId : null;
        }
    }
}
