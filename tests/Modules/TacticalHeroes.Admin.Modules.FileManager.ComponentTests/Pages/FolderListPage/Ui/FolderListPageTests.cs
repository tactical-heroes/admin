using System.Security.Claims;
using System.Web;

using Microsoft.AspNetCore.Components.Web;

using MudBlazor;

using TacticalHeroes.Admin.Shared.Ui.Inputs;

using FolderList = TacticalHeroes.Admin.Modules.FileManager.Pages.FolderListPage.Ui.FolderListPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Pages.FolderListPage.Ui;

public sealed class FolderListPageTests : FolderTestContext
{
    [Fact(DisplayName = "Render should show the file type display name returned by the API when folders are loaded")]
    public void Render_Should_ShowFileTypeDisplayNameFromApi_When_FoldersAreLoaded()
    {
        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.FindAll("tbody td")
            .ShouldContain(cell => cell.TextContent.Trim() == "Personal storage"));
    }

    [Theory(DisplayName = "OnInitializedAsync should limit types when read permission is scoped")]
    [InlineData(Permissions.Avatars.Read, "Avatar")]
    [InlineData(Permissions.PersonalFiles.ReadOwn, "Personal")]
    [InlineData(Permissions.PersonalFiles.ReadAll, "Personal")]
    public void OnInitializedAsync_Should_LimitTypes_When_ReadPermissionIsScoped(string permission, string type)
    {
        Grant(permission);

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        HttpUtility.ParseQueryString(Handler.Requests.Single().Query)["allowedFileType"].ShouldBe(type);
        component.FindAll("a[href='/folders/new']").ShouldBeEmpty();
        component.FindAll("[aria-label='Удалить папку']").ShouldBeEmpty();
    }

    [Theory(DisplayName = "Render should check the current user when creation is scoped")]
    [InlineData(Permissions.Avatars.Create, false, true)]
    [InlineData(Permissions.PersonalFiles.CreateAll, false, true)]
    [InlineData(Permissions.PersonalFiles.CreateOwn, false, false)]
    [InlineData(Permissions.PersonalFiles.CreateOwn, true, true)]
    public void Render_Should_CheckCurrentUser_When_CreationIsScoped(string permission, bool hasUserId, bool visible)
    {
        if (hasUserId)
        {
            Grant(Permissions.PersonalFiles.ReadOwn, permission);
        }
        else
        {
            Authorization.SetClaims(
                new Claim("permission", Permissions.PersonalFiles.ReadOwn), new Claim("permission", permission));
        }

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        component.FindAll("a[href='/folders/new']").Count.ShouldBe(visible ? 1 : 0);
    }

    [Fact(DisplayName = "Render should restore filters and link parents when opened from url")]
    public void Render_Should_RestoreFiltersAndLinkParents_When_OpenedFromUrl()
    {
        Navigation.NavigateTo($"/folders?page=2&pageSize=25&search=Let&allowedFileType=Personal&userId={UserId}&sort=Name%3Adesc");

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        Handler.Requests.Single().AbsolutePath.ShouldBe("/api/v1/folders");
        var query = HttpUtility.ParseQueryString(Handler.Requests.Single().Query);
        query["pageNumber"].ShouldBe("2");
        query["pageSize"].ShouldBe("25");
        query["fields"].ShouldBe("Name:desc");
        query["search"].ShouldBe("Let");
        query["allowedFileType"].ShouldBe("Personal");
        query["userId"].ShouldBe(UserId.ToString());
        component.Find("a.entity-link").GetAttribute("href").ShouldBe(FileManagerRoutes.Folder(ParentId));
        component.Find("a[href='/folders/new']").ShouldNotBeNull();
    }

    [Fact(DisplayName = "Render should omit the owner when opening an avatar filter link")]
    public void Render_Should_OmitOwner_When_OpeningAnAvatarFilterLink()
    {
        Navigation.NavigateTo($"/folders?allowedFileType=avatar&userId={OwnerId}");

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        var query = HttpUtility.ParseQueryString(Handler.Requests.Single().Query);
        query["allowedFileType"].ShouldBe("Avatar");
        query["userId"].ShouldBeNull();
    }

    [Fact(DisplayName = "Render should use the owner identifier when filtering another user")]
    public void Render_Should_UseOwnerIdentifier_When_FilteringAnotherUser()
    {
        Navigation.NavigateTo($"/folders?allowedFileType=Personal&userId={OwnerId}");

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        component.FindComponent<MudTextField<Guid?>>().Find("input").GetAttribute("value").ShouldBe(OwnerId.ToString());
        var request = Handler.Requests.Single();
        request.AbsolutePath.ShouldBe("/api/v1/folders");
        HttpUtility.ParseQueryString(request.Query)["userId"].ShouldBe(OwnerId.ToString());
    }

    [Fact(DisplayName = "ApplySearch should trim search and reset page when filter changes")]
    public async Task ApplySearch_Should_TrimSearchAndResetPage_When_FilterChanges()
    {
        Navigation.NavigateTo("/folders?page=2");
        var component = Render<FolderList>();
        var input = component.FindComponent<DebouncedTextFilter>().Instance;

        await component.InvokeAsync(() => input.ValueChanged.InvokeAsync("  Let  "));
        await component.InvokeAsync(() => input.OnFilterChanged.InvokeAsync());

        Navigation.Uri.ShouldEndWith("/folders?search=Let");
    }

    [Fact(DisplayName = "Render should limit own deletion when all folders are readable")]
    public void Render_Should_LimitOwnDeletion_When_AllFoldersAreReadable()
    {
        Grant(Permissions.PersonalFiles.ReadAll, Permissions.PersonalFiles.DeleteOwn);
        var component = Render<FolderList>();
        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        component.FindAll("[aria-label='Удалить папку']").ShouldBeEmpty();

        Navigation.NavigateTo($"/folders?userId={UserId}");

        component.WaitForAssertion(() => component.FindAll("[aria-label='Удалить папку']").Count.ShouldBe(2));
    }

    [Fact(DisplayName = "DeleteFolderAsync should warn and refresh when deletion is confirmed")]
    public async Task DeleteFolderAsync_Should_WarnAndRefresh_When_DeletionIsConfirmed()
    {
        var dialogs = Render<MudDialogProvider>();
        var component = Render<FolderList>();
        var button = component.WaitForElement("button[aria-label='Удалить папку']");

        Task click = button.ClickAsync(new MouseEventArgs());
        dialogs.WaitForAssertion(() => dialogs.Markup.ShouldContain("папку со всем содержимым"));
        Handler.WriteMethod.ShouldBeNull();
        dialogs.FindAll("button").Single(candidate => candidate.TextContent.Trim() == "Удалить").Click();
        await click;

        component.WaitForAssertion(() => component.Markup.ShouldContain("Папки не найдены"));
        Handler.WriteMethod.ShouldBe(HttpMethod.Delete);
        Handler.Requests[1].AbsolutePath.ShouldBe("/api/v1/folders/" + FolderId);
        Handler.Requests.Count.ShouldBe(3);
    }
}
