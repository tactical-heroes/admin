using Microsoft.AspNetCore.Components;

using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Api;
using TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Model;

namespace TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Ui;

public partial class FolderBrowserPage(
    FolderBrowserApi folderBrowserApi,
    NavigationManager navigation)
    : MudPagedListComponentBase<FolderItem, FolderFilter, FolderContents>(
        folderBrowserApi.GetPageAsync,
        FileManagerRoutes.Files,
        navigation)
{
    private static readonly string[] SizeUnits = ["Б", "КБ", "МБ", "ГБ", "ТБ"];

    [SupplyParameterFromQuery(Name = "folderId")]
    public string? FolderId { get; set; }

    private Guid? CurrentFolderId
    {
        get
        {
            if (string.IsNullOrWhiteSpace(FolderId))
            {
                return null;
            }

            return Guid.TryParse(FolderId, out Guid id) ? id : Guid.Empty;
        }
    }

    protected override FolderFilter AppliedFilter => new() { FolderId = CurrentFolderId };

    private IReadOnlyList<FolderBreadcrumb> Breadcrumbs => IsLoading ? [] : Page?.Breadcrumbs ?? [];

    private Guid? ParentId => Breadcrumbs.Count > 1 ? Breadcrumbs[^2].Id : null;

    private string FolderHref(Guid? id) => RouteUriBuilder.BuildPaged(
        FileManagerRoutes.Files,
        new FolderFilter { FolderId = id },
        1,
        CurrentPageSize,
        AppliedSorting);

    private static string FormatSize(long? bytes)
    {
        if (bytes is null)
        {
            return "—";
        }

        double size = bytes.Value;
        int unit = 0;
        while (size >= 1024 && unit < SizeUnits.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return $"{size:0.#} {SizeUnits[unit]}";
    }
}
