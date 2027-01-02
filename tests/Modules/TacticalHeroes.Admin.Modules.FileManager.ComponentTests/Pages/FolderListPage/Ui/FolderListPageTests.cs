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

    [Theory(DisplayName = "OnInitializedAsync should select the only readable type when catalog has one item")]
    [InlineData("Avatar")]
    [InlineData("Personal")]
    [InlineData("Archive")]
    public void OnInitializedAsync_Should_SelectOnlyReadableType_When_CatalogHasOneItem(string type)
    {
        Handler.FileTypes = [type];

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        HttpUtility.ParseQueryString(Handler.Requests.Last().Query)["AllowedFileTypes"].ShouldBe(type);
    }

    [Theory(DisplayName = "Render should show creation when page includes create action")]
    [InlineData(true)]
    [InlineData(false)]
    public void Render_Should_ShowCreation_When_PageIncludesCreateAction(bool canCreate)
    {
        Handler.PageActions = canCreate ? ["CreateFolder"] : [];

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        component.FindAll("a[href='/folders/new']").Count.ShouldBe(canCreate ? 1 : 0);
    }

    [Fact(DisplayName = "LoadFileTypesAsync should expose the error when catalog fails")]
    public void LoadFileTypesAsync_Should_ExposeError_When_CatalogFails()
    {
        Handler.FailFileTypes = true;

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Instance.FileTypesError.ShouldNotBeNullOrWhiteSpace());
    }

    [Fact(DisplayName = "ReloadAsync should apply the type filter when catalog recovers")]
    public void ReloadAsync_Should_ApplyTypeFilter_When_CatalogRecovers()
    {
        Handler.FailFileTypes = true;
        Handler.FileTypes = ["Archive"];
        var component = Render<FolderList>();
        var retry = component.WaitForElement(".mud-alert button");

        Handler.FailFileTypes = false;
        retry.Click();

        component.WaitForAssertion(() =>
        {
            component.Instance.FileTypesError.ShouldBeNull();
            HttpUtility.ParseQueryString(Handler.Requests.Last().Query)["AllowedFileTypes"].ShouldBe("Archive");
        });
    }

    [Fact(DisplayName = "Render should restore filters and link parents when opened from url")]
    public void Render_Should_RestoreFiltersAndLinkParents_When_OpenedFromUrl()
    {
        Navigation.NavigateTo($"/folders?page=2&pageSize=25&search=Let&allowedFileType=Personal&userId={UserId}&sort=Name%3Adesc");

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        Handler.Requests.Last().AbsolutePath.ShouldBe("/api/v1/folders");
        var query = HttpUtility.ParseQueryString(Handler.Requests.Last().Query);
        query["pageNumber"].ShouldBe("2");
        query["pageSize"].ShouldBe("25");
        query["fields"].ShouldBe("Name:desc");
        query["search"].ShouldBe("Let");
        query["AllowedFileTypes"].ShouldBe("Personal");
        query["userId"].ShouldBe(UserId.ToString());
        component.Find("a.entity-link").GetAttribute("href").ShouldBe(FileManagerRoutes.Folder(ParentId));
        component.Find("a[href='/folders/new']").ShouldNotBeNull();
    }

    [Fact(DisplayName = "Render should send the owner when opening type filter link")]
    public void Render_Should_SendOwner_When_OpeningTypeFilterLink()
    {
        Navigation.NavigateTo($"/folders?allowedFileType=avatar&userId={OwnerId}");

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        var query = HttpUtility.ParseQueryString(Handler.Requests.Last().Query);
        query["AllowedFileTypes"].ShouldBe("Avatar");
        query["userId"].ShouldBe(OwnerId.ToString());
    }

    [Fact(DisplayName = "Render should use the owner identifier when filtering another user")]
    public void Render_Should_UseOwnerIdentifier_When_FilteringAnotherUser()
    {
        Navigation.NavigateTo($"/folders?allowedFileType=Personal&userId={OwnerId}");

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        component.FindComponent<MudTextField<Guid?>>().Find("input").GetAttribute("value").ShouldBe(OwnerId.ToString());
        var request = Handler.Requests.Last();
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

    [Fact(DisplayName = "Render should omit delete when row lacks delete action")]
    public void Render_Should_OmitDelete_When_RowLacksDeleteAction()
    {
        Handler.RowActions = ["Rename", "Move"];

        var component = Render<FolderList>();

        component.WaitForAssertion(() => component.Markup.ShouldContain("Letters"));
        component.FindAll("[aria-label='Удалить папку']").ShouldBeEmpty();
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
        Handler.Requests[2].AbsolutePath.ShouldBe("/api/v1/folders/" + FolderId);
        Handler.Requests.Count.ShouldBe(4);
    }
}
