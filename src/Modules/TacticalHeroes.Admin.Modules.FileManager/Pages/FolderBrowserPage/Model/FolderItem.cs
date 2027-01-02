namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Model;

public sealed class FolderItem
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsFolder { get; set; }

    public string Type { get; set; } = string.Empty;

    public string TypeDisplayName { get; set; } = string.Empty;

    public long? Size { get; set; }
}
