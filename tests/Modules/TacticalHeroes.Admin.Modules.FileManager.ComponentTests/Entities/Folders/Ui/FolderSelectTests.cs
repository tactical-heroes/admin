using System.Web;

using MudBlazor;

using UpdateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui.UpdateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Entities.Folders.Ui;

public sealed class FolderSelectTests : FolderTestContext
{
    [Fact(DisplayName = "GetName should use the supplied label when the parent is already known")]
    public void GetName_Should_UseSuppliedLabel_When_TheParentIsAlreadyKnown()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));

        var parent = ParentPicker(component);

        parent.ToStringFunc!(ParentId).ShouldBe("Papers");
        parent.ToStringFunc(null).ShouldBeNullOrEmpty();
        Handler.Requests.Single().AbsolutePath.ShouldBe("/api/v1/folders/" + FolderId);
    }

    [Fact(DisplayName = "SetValueAsync should update both fields when parent is selected")]
    public async Task SetValueAsync_Should_UpdateBothFields_When_ParentIsSelected()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = ParentPicker(component);
        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(null));
        await component.InvokeAsync(parent.OpenMenuAsync);

        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(ParentId));

        component.Instance.Model.ParentId.ShouldBe(ParentId);
        component.Instance.Model.ParentName.ShouldBe("Papers");
    }

    [Fact(DisplayName = "SearchAsync should scope search and exclude self when loading parents")]
    public async Task SearchAsync_Should_ScopeSearchAndExcludeSelf_When_LoadingParents()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = ParentPicker(component);

        var options = await parent.SearchFunc!(" Pap ", Xunit.TestContext.Current.CancellationToken)!;

        options!.Single().ShouldBe(ParentId);
        var query = HttpUtility.ParseQueryString(Handler.Requests[^1].Query);
        query["search"].ShouldBe("Pap");
        query["userId"].ShouldBe(OwnerId.ToString());
        query["allowedFileType"].ShouldBe("Personal");
    }

    [Fact(DisplayName = "ChangePageAsync should fetch the next page when paging parent options")]
    public async Task ChangePageAsync_Should_FetchNextPage_When_PagingParentOptions()
    {
        Handler.Pages = 2;
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = ParentPicker(component);
        await component.InvokeAsync(parent.OpenMenuAsync);
        var pagination = Popovers.FindComponent<MudPagination>();

        await component.InvokeAsync(() => pagination.Instance.SelectedChanged.InvokeAsync(2));

        HttpUtility.ParseQueryString(Handler.Requests[^1].Query)["pageNumber"].ShouldBe("2");
    }
}
