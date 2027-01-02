using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

using UpdateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui.UpdateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Pages.UpdateFolderPage.Ui;

public sealed class UpdateFolderPageTests : FolderTestContext
{
    [Fact(DisplayName = "Render should lock type and owner when folder has parent")]
    public void Render_Should_LockTypeAndOwner_When_FolderHasParent()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));

        component.WaitForAssertion(() =>
        {
            component.FindComponent<MudSelect<string>>().Instance.Disabled.ShouldBeTrue();
            component.FindComponent<OwnerSelect>().Instance.Disabled.ShouldBeTrue();
        });
    }

    [Fact(DisplayName = "Render should enable only rename when api returns only rename")]
    public void Render_Should_EnableOnlyRename_When_ApiReturnsOnlyRename()
    {
        Handler.DetailActions = ["Rename"];
        Handler.HasParent = false;

        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));

        component.WaitForAssertion(() =>
        {
            component.Find("input").HasAttribute("disabled").ShouldBeFalse();
            component.FindComponent<MudSelect<string>>().Instance.Disabled.ShouldBeTrue();
            component.FindComponent<OwnerSelect>().Instance.Disabled.ShouldBeTrue();
            ParentPicker(component).Disabled.ShouldBeTrue();
        });
    }

    [Fact(DisplayName = "OnInitializedAsync should prevent editing when api returns no edit actions")]
    public void OnInitializedAsync_Should_PreventEditing_When_ApiReturnsNoEditActions()
    {
        Handler.DetailActions = [];

        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));

        component.WaitForAssertion(() => component.Instance.Model.UserId.ShouldBe(OwnerId));
        component.Find("input").HasAttribute("disabled").ShouldBeTrue();
        component.FindAll(".submit-action").ShouldBeEmpty();
    }

    [Fact(DisplayName = "ChangeParentAsync should adopt scope when parent has another type")]
    public async Task ChangeParentAsync_Should_AdoptScope_When_ParentHasAnotherType()
    {
        Handler.ParentType = "Archive";
        Handler.ParentOwner = null;
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var parent = ParentPicker(component);

        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(ParentId));

        component.Instance.Model.AllowedFileType.ShouldBe("Archive");
        component.Instance.Model.UserId.ShouldBeNull();
        component.FindComponent<MudSelect<string>>().Instance.Disabled.ShouldBeTrue();
    }

    [Fact(DisplayName = "Submit should rename and remove parent when parent is cleared")]
    public async Task Submit_Should_RenameAndRemoveParent_When_ParentIsCleared()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        component.WaitForAssertion(() => component.Instance.Model.ParentId.ShouldBe(ParentId));
        component.Find("input").Change("Notes");
        var parent = ParentPicker(component);
        component.Instance.Model.ParentName.ShouldBe("Papers");
        await component.InvokeAsync(parent.ClearAsync);
        component.Instance.Model.ParentId.ShouldBeNull();
        component.Instance.Model.ParentName.ShouldBeNull();

        component.Find(".submit-action").Click();

        component.WaitForAssertion(() => Navigation.Uri.ShouldEndWith(FileManagerRoutes.Folders));
        Handler.WriteMethod.ShouldBe(HttpMethod.Put);
        Handler.Requests[^1].AbsolutePath.ShouldBe("/api/v1/folders/" + FolderId);
        Handler.Body.GetProperty("name").GetString().ShouldBe("Notes");
        Handler.Body.GetProperty("userId").GetGuid().ShouldBe(OwnerId);
        Handler.Body.TryGetProperty("parentId", out _).ShouldBeFalse();
    }

    [Fact(DisplayName = "Render should reload details when retry succeeds")]
    public void Render_Should_ReloadDetails_When_RetrySucceeds()
    {
        Handler.Fail = true;
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        component.WaitForAssertion(() => component.Markup.ShouldContain("Request failed."));

        Handler.Fail = false;
        component.FindAll("button").Single(button => button.TextContent.Trim() == "Повторить").Click();

        component.WaitForAssertion(() => component.Instance.Model.Name.ShouldBe("Letters"));
        component.Markup.ShouldNotContain("Request failed.");
    }
}
