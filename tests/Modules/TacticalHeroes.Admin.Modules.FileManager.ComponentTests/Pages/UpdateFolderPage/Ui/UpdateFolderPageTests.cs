using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

using UpdateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui.UpdateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Pages.UpdateFolderPage.Ui;

public sealed class UpdateFolderPageTests : FolderTestContext
{
    [Fact(DisplayName = "OnInitializedAsync should prevent editing when another user owns the folder")]
    public void OnInitializedAsync_Should_PreventEditing_When_AnotherUserOwnsTheFolder()
    {
        Grant(Permissions.PersonalFiles.ReadAll, Permissions.PersonalFiles.UpdateOwn);

        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));

        component.WaitForAssertion(() => component.Instance.Model.UserId.ShouldBe(OwnerId));
        component.Find("input").HasAttribute("disabled").ShouldBeTrue();
        component.FindAll(".submit-action").ShouldBeEmpty();
        Handler.Requests.Count.ShouldBe(1);
    }

    [Fact(DisplayName = "Submit should rename and move to root when parent is cleared")]
    public async Task Submit_Should_RenameAndMoveToRoot_When_ParentIsCleared()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        component.WaitForAssertion(() => component.Instance.Model.ParentId.ShouldBe(ParentId));
        component.Find("input").Change("Notes");
        var parent = component.FindComponents<MudAutocomplete<FolderOption>>().Last().Instance;
        component.Instance.Model.ParentName.ShouldBe("Papers");
        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(null));

        component.Find(".submit-action").Click();

        component.WaitForAssertion(() => Navigation.Uri.ShouldEndWith(FileManagerRoutes.Folders));
        Handler.WriteMethod.ShouldBe(HttpMethod.Put);
        Handler.Requests.Last().AbsolutePath.ShouldBe("/api/v1/folders/" + FolderId);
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
