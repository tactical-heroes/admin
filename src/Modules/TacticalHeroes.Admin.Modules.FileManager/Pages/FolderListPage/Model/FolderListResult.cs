using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Model;

public sealed class FolderListResult : PaginationResult<FolderListItem>
{
    public List<FileManagerAction?> Actions { get; set; } = [];
}
