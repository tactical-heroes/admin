using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Model;

public sealed class UpdateFolderFormModel
{
    public string Name { get; set; } = string.Empty;

    public FileType? AllowedFileType { get; set; }

    public Guid? UserId { get; set; }

    public Guid? ParentId { get; set; }

    public string? ParentName { get; set; }

    public void ChangeType(FileType? type, Guid? currentUserId)
    {
        if (AllowedFileType != type)
        {
            AllowedFileType = type;
            UserId = type == FileType.Personal ? currentUserId : null;
            ClearParent();
        }
    }

    public void ChangeOwner(Guid? userId)
    {
        if (UserId != userId)
        {
            UserId = userId;
            ClearParent();
        }
    }

    private void ClearParent()
    {
        ParentId = null;
        ParentName = null;
    }
}
