namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Model;

public sealed class FolderContents : PaginationResult<FolderItem>
{
    public IReadOnlyList<FolderBreadcrumb> Breadcrumbs { get; set; } = [];
}
