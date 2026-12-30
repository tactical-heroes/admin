using MudBlazor;

using TacticalHeroes.Admin.Api.Generated.Models;
using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

using CreateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Ui.CreateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Pages.CreateFolderPage.Ui;

public sealed class CreateFolderPageTests : FolderTestContext
{
    [Fact(DisplayName = "ChangeType should use the current owner when switching to personal files")]
    public async Task ChangeType_Should_UseCurrentOwner_When_SwitchingToPersonalFiles()
    {
        var component = Render<CreateFolder>();
        var select = component.FindComponent<MudSelect<FileType?>>().Instance;
        await component.InvokeAsync(() => select.ValueChanged.InvokeAsync(FileType.Avatar));

        await component.InvokeAsync(() => select.ValueChanged.InvokeAsync(FileType.Personal));

        component.Instance.Model.UserId.ShouldBe(UserId);
        Handler.Requests.ShouldBeEmpty();
    }

    [Fact(DisplayName = "ChangeOwner should clear parent when selecting a different owner")]
    public async Task ChangeOwner_Should_ClearParent_When_SelectingADifferentOwner()
    {
        var component = Render<CreateFolder>();
        var parent = ParentPicker(component);
        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(ParentId));
        var owner = component.FindComponent<OwnerSelect>().Instance;

        await component.InvokeAsync(() => owner.ValueChanged.InvokeAsync(OwnerId));

        component.Instance.Model.ParentId.ShouldBeNull();
        component.Instance.Model.UserId.ShouldBe(OwnerId);
    }

    [Theory(DisplayName = "OnInitializedAsync should choose a permitted type when creation is scoped")]
    [InlineData(Permissions.Avatars.Create, FileType.Avatar)]
    [InlineData(Permissions.PersonalFiles.CreateOwn, FileType.Personal)]
    public void OnInitializedAsync_Should_ChoosePermittedType_When_CreationIsScoped(string permission, FileType type)
    {
        Grant(permission);

        var component = Render<CreateFolder>();

        component.Instance.Model.AllowedFileType.ShouldBe(type);
        component.Instance.Model.UserId.ShouldBe(type == FileType.Avatar ? null : UserId);
        component.FindComponent<MudSelect<FileType?>>().Instance.Disabled.ShouldBeTrue();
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
        Handler.Requests.Single().AbsolutePath.ShouldBe("/api/v1/folders");
        Handler.Body.GetProperty("name").GetString().ShouldBe("Notes");
        Handler.Body.GetProperty("allowedFileType").GetString().ShouldBe("Personal");
        Handler.Body.GetProperty("userId").GetGuid().ShouldBe(UserId);
        Handler.Body.GetProperty("parentId").GetGuid().ShouldBe(ParentId);
    }

    [Fact(DisplayName = "Submit should omit owner when creating an avatar folder")]
    public void Submit_Should_OmitOwner_When_CreatingAnAvatarFolder()
    {
        Grant(Permissions.Avatars.Read, Permissions.Avatars.Create);
        var component = Render<CreateFolder>();
        component.Find("input").Change("Icons");

        component.Find(".submit-action").Click();

        component.WaitForAssertion(() => Handler.WriteMethod.ShouldBe(HttpMethod.Post));
        Handler.Body.GetProperty("allowedFileType").GetString().ShouldBe("Avatar");
        Handler.Body.TryGetProperty("userId", out _).ShouldBeFalse();
    }

    [Fact(DisplayName = "Submit should return to list when created type cannot be read")]
    public void Submit_Should_ReturnToList_When_CreatedTypeCannotBeRead()
    {
        Grant(Permissions.PersonalFiles.ReadOwn, Permissions.Avatars.Create);
        var component = Render<CreateFolder>();
        component.Find("input").Change("Icons");

        component.Find(".submit-action").Click();

        component.WaitForAssertion(() => Navigation.Uri.ShouldEndWith(FileManagerRoutes.Folders));
        Handler.WriteMethod.ShouldBe(HttpMethod.Post);
    }
}
