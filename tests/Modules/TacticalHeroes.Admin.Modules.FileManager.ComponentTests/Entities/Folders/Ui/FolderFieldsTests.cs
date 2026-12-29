using System.Web;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Ui;

using UpdateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui.UpdateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Entities.Folders.Ui;

public sealed class FolderFieldsTests : FolderTestContext
{
    [Fact(DisplayName = "ChangeType should clear owner and parent when switching to avatars")]
    public async Task ChangeType_Should_ClearOwnerAndParent_When_SwitchingToAvatars()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var select = component.FindComponent<MudSelect<string>>().Instance;

        await component.InvokeAsync(() => select.ValueChanged.InvokeAsync("Avatar"));

        component.Instance.Model.UserId.ShouldBeNull();
        component.Instance.Model.ParentId.ShouldBeNull();
        component.FindComponents<FolderOwnerPicker>().ShouldBeEmpty();
    }

    [Fact(DisplayName = "ChangeOwner should clear parent when owner changes")]
    public async Task ChangeOwner_Should_ClearParent_When_OwnerChanges()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var picker = component.FindComponent<FolderOwnerPicker>().Instance;

        await component.InvokeAsync(() => picker.ValueChanged.InvokeAsync(UserId));

        component.Instance.Model.UserId.ShouldBe(UserId);
        component.Instance.Model.ParentId.ShouldBeNull();
        component.Instance.Model.ParentName.ShouldBeNull();
    }

    [Fact(DisplayName = "ChangeParent should update both fields when parent is selected")]
    public async Task ChangeParent_Should_UpdateBothFields_When_ParentIsSelected()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = component.FindComponents<MudAutocomplete<FolderOption>>().Last().Instance;
        var selected = new FolderOption { Id = Guid.NewGuid(), Name = "Mail" };

        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(selected));

        component.Instance.Model.ParentId.ShouldBe(selected.Id);
        component.Instance.Model.ParentName.ShouldBe(selected.Name);
    }

    [Fact(DisplayName = "SearchParentsAsync should scope search and exclude self when loading parents")]
    public async Task SearchParentsAsync_Should_ScopeSearchAndExcludeSelf_When_LoadingParents()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = component.FindComponents<MudAutocomplete<FolderOption>>().Last().Instance;

        var options = await parent.SearchFunc!(" Pap ", Xunit.TestContext.Current.CancellationToken)!;

        options!.Single().Id.ShouldBe(ParentId);
        var query = HttpUtility.ParseQueryString(Handler.Requests.Last().Query);
        query["search"].ShouldBe("Pap");
        query["userId"].ShouldBe(OwnerId.ToString());
        query["allowedFileType"].ShouldBe("Personal");
    }

    [Fact(DisplayName = "ChangeParentPageAsync should fetch the next page when paging parent options")]
    public async Task ChangeParentPageAsync_Should_FetchNextPage_When_PagingParentOptions()
    {
        Handler.Pages = 2;
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = component.FindComponents<MudAutocomplete<FolderOption>>().Last().Instance;
        await component.InvokeAsync(parent.OpenMenuAsync);
        var pagination = Popovers.FindComponent<MudPagination>();

        await component.InvokeAsync(() => pagination.Instance.SelectedChanged.InvokeAsync(2));

        HttpUtility.ParseQueryString(Handler.Requests.Last().Query)["pageNumber"].ShouldBe("2");
    }
}
