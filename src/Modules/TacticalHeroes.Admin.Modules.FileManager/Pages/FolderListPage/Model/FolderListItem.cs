using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

public sealed class FolderListItem
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public FileType? AllowedFileType { get; set; }

    public Guid? ParentId { get; set; }

    public string? ParentName { get; set; }

    public string TypeDisplayName => AllowedFileType switch
    {
        FileType.Avatar => "Аватары",
        FileType.Personal => "Личные файлы",
        _ => "—",
    };
}
