using System.Web;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Ui;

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
        Handler.Requests.Count(uri => uri.AbsolutePath == "/api/v1/folders/" + FolderId).ShouldBe(1);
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
        Handler.DetailActions = ["Move"];
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = ParentPicker(component);

        var options = await parent.SearchFunc!(" Pap ", Xunit.TestContext.Current.CancellationToken)!;

        options!.Single().ShouldBe(ParentId);
        var query = HttpUtility.ParseQueryString(Handler.Requests[^1].Query);
        Handler.Requests[^1].AbsolutePath.ShouldBe("/api/v1/folders/select-options");
        query["limit"].ShouldBe("20");
        query["search"].ShouldBe("Pap");
        query["userId"].ShouldBe(OwnerId.ToString());
        query["AllowedFileTypes"].ShouldBe("Personal");
    }

    [Fact(DisplayName = "LoadOptionsAsync should use the latest filters when folder parameters change")]
    public async Task LoadOptionsAsync_Should_UseLatestFilters_When_FolderParametersChange()
    {
        var component = Render<FolderSelect>(parameters => parameters
            .Add(select => select.AllowedFileType, "Personal")
            .Add(select => select.UserId, OwnerId));
        var picker = ParentPicker(component);
        var cancellationToken = Xunit.TestContext.Current.CancellationToken;
        await picker.SearchFunc!("Pap", cancellationToken)!;

        component.Render(parameters => parameters
            .Add(select => select.MaxItems, 7)
            .Add(select => select.AllowedFileType, "Avatar")
            .Add(select => select.UserId, null));
        await picker.SearchFunc!("Pap", cancellationToken)!;

        Handler.Requests.Count.ShouldBe(2);
        var query = HttpUtility.ParseQueryString(Handler.Requests[^1].Query);
        query["limit"].ShouldBe("7");
        query["AllowedFileTypes"].ShouldBe("Avatar");
        query["userId"].ShouldBeNull();
    }

    [Theory(DisplayName = "SearchAsync should skip requests when trimmed search is shorter than three characters")]
    [InlineData(" Я ")]
    [InlineData(" Па ")]
    public async Task SearchAsync_Should_SkipRequests_When_TrimmedSearchIsShorterThanThreeCharacters(string search)
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = ParentPicker(component);

        var options = await parent.SearchFunc!(search, Xunit.TestContext.Current.CancellationToken)!;

        options!.ShouldBeEmpty();
        Handler.Requests.Count(uri => uri.AbsolutePath == "/api/v1/folders/" + FolderId).ShouldBe(1);
    }
}
