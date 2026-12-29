using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

using CreateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.CreateFolderPage.Ui.CreateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Pages.CreateFolderPage.Ui;

public sealed class CreateFolderPageTests : FolderTestContext
{
    [Theory(DisplayName = "OnInitializedAsync should choose a permitted type when creation is scoped")]
    [InlineData(Permissions.Avatars.Create, "Avatar")]
    [InlineData(Permissions.PersonalFiles.CreateOwn, "Personal")]
    public void OnInitializedAsync_Should_ChoosePermittedType_When_CreationIsScoped(string permission, string type)
    {
        Grant(permission);

        var component = Render<CreateFolder>();

        component.Instance.Model.AllowedFileType.ShouldBe(type);
        component.Instance.Model.UserId.ShouldBe(type == "Avatar" ? null : UserId);
        component.FindComponent<MudSelect<string>>().Instance.Disabled.ShouldBeTrue();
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
        var parent = component.FindComponents<MudAutocomplete<FolderOption>>().Last().Instance;
        await component.InvokeAsync(() => parent.ValueChanged.InvokeAsync(new() { Id = ParentId, Name = "Papers" }));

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
