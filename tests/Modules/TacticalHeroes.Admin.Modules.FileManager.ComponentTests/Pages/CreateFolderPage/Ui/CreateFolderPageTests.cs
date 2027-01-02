using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

using CreateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Ui.CreateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Pages.CreateFolderPage.Ui;

public sealed class CreateFolderPageTests : FolderTestContext
{
    [Fact(DisplayName = "OnInitializedAsync should display the first type from the API when no type is selected")]
    public void OnInitializedAsync_Should_DisplayFirstTypeFromApi_When_NoTypeIsSelected()
    {
        Handler.FileTypes = ["Archive", "Avatar"];

        var component = Render<CreateFolder>();

        component.WaitForAssertion(() =>
        {
            component.Instance.Model.AllowedFileType.ShouldBe("Archive");
            component.Markup.ShouldContain("Archive storage");
        });
    }

    [Fact(DisplayName = "ChangeParentAsync should inherit and lock the type and owner when selecting parent")]
    public async Task ChangeParentAsync_Should_InheritAndLockTypeAndOwner_When_SelectingParent()
    {
        Handler.FileTypes = ["Avatar", "Personal"];
        var component = Render<CreateFolder>();
        var parent = ParentPicker(component);

        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(ParentId));

        component.Instance.Model.ParentId.ShouldBe(ParentId);
        component.Instance.Model.AllowedFileType.ShouldBe("Personal");
        component.Instance.Model.UserId.ShouldBe(OwnerId);
        component.FindComponent<MudSelect<string>>().Instance.Disabled.ShouldBeTrue();
        component.FindComponent<OwnerSelect>().Instance.Disabled.ShouldBeTrue();
    }

    [Theory(DisplayName = "Submit should reject invalid names when folder name is invalid")]
    [InlineData("")]
    [InlineData(" .. ")]
    [InlineData(".")]
    [InlineData("one/two")]
    [InlineData("one\\two")]
    [InlineData("one\ttwo")]
    public void Submit_Should_RejectInvalidNames_When_FolderNameIsInvalid(string name)
    {
        var component = Render<CreateFolder>();
        component.Find("input").Change(name);

        component.Find(".submit-action").Click();

        component.WaitForAssertion(() => component.Find(".mud-input-error").ShouldNotBeNull());
        Handler.WriteMethod.ShouldBeNull();
    }

    [Fact(DisplayName = "Submit should post target and navigate when personal folder is valid")]
    public async Task Submit_Should_PostTargetAndNavigate_When_PersonalFolderIsValid()
    {
        var component = Render<CreateFolder>();
        component.Find("input").Change("Notes");
        var parent = ParentPicker(component);
        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(ParentId));

        component.Find(".submit-action").Click();

        component.WaitForAssertion(() => Navigation.Uri.ShouldEndWith(FileManagerRoutes.Folder(FolderId)));
        Handler.WriteMethod.ShouldBe(HttpMethod.Post);
        Handler.Requests[^1].AbsolutePath.ShouldBe("/api/v1/folders");
        Handler.Body.GetProperty("name").GetString().ShouldBe("Notes");
        Handler.Body.GetProperty("allowedFileType").GetString().ShouldBe("Personal");
        Handler.Body.GetProperty("userId").GetGuid().ShouldBe(OwnerId);
        Handler.Body.GetProperty("parentId").GetGuid().ShouldBe(ParentId);
    }

    [Fact(DisplayName = "Submit should omit owner and navigate to details when no owner is selected")]
    public void Submit_Should_OmitOwnerAndNavigateToDetails_When_NoOwnerIsSelected()
    {
        Handler.FileTypes = ["Avatar"];
        var component = Render<CreateFolder>();
        component.Find("input").Change("Icons");

        component.Find(".submit-action").Click();

        component.WaitForAssertion(() => Navigation.Uri.ShouldEndWith(FileManagerRoutes.Folder(FolderId)));
        Handler.WriteMethod.ShouldBe(HttpMethod.Post);
        Handler.Body.GetProperty("allowedFileType").GetString().ShouldBe("Avatar");
        Handler.Body.TryGetProperty("userId", out _).ShouldBeFalse();
    }
}
