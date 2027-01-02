namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Model;

public sealed class FolderContents
{
    public IReadOnlyList<FolderBreadcrumb> Breadcrumbs { get; set; } = [];

    public PaginationResult<FolderItem> Contents { get; set; } = new();
}
