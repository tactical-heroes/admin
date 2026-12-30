using MudBlazor;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

using UpdateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui.UpdateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Pages.UpdateFolderPage.Ui;

public sealed class UpdateFolderPageTests : FolderTestContext
{
    [Fact(DisplayName = "ChangeType should clear owner and parent when switching to avatars")]
    public async Task ChangeType_Should_ClearOwnerAndParent_When_SwitchingToAvatars()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var select = component.FindComponent<MudSelect<FileType?>>().Instance;

        await component.InvokeAsync(() => select.ValueChanged.InvokeAsync(FileType.Avatar));

        component.Instance.Model.UserId.ShouldBeNull();
        component.Instance.Model.ParentId.ShouldBeNull();
        component.Instance.Model.ParentName.ShouldBeNull();
        component.FindComponents<OwnerSelect>().ShouldBeEmpty();
    }

    [Fact(DisplayName = "ChangeOwner should preserve the parent when type and owner stay the same")]
    public async Task ChangeOwner_Should_PreserveParent_When_TypeAndOwnerStayTheSame()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var select = component.FindComponent<MudSelect<FileType?>>().Instance;
        var owner = component.FindComponent<OwnerSelect>().Instance;

        await component.InvokeAsync(() => select.ValueChanged.InvokeAsync(FileType.Personal));
        await component.InvokeAsync(() => owner.ValueChanged.InvokeAsync(OwnerId));

        component.Instance.Model.UserId.ShouldBe(OwnerId);
        component.Instance.Model.ParentId.ShouldBe(ParentId);
        component.Instance.Model.ParentName.ShouldBe("Papers");
    }

    [Fact(DisplayName = "ChangeOwner should clear parent when owner changes")]
    public async Task ChangeOwner_Should_ClearParent_When_OwnerChanges()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var picker = component.FindComponent<OwnerSelect>().Instance;

        await component.InvokeAsync(() => picker.ValueChanged.InvokeAsync(UserId));

        component.Instance.Model.UserId.ShouldBe(UserId);
        component.Instance.Model.ParentId.ShouldBeNull();
        component.Instance.Model.ParentName.ShouldBeNull();
    }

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
