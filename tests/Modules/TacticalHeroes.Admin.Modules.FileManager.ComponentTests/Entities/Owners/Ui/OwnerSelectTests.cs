using System.Web;

using Microsoft.AspNetCore.Components.Web;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Owners.Ui;

using UpdateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui.UpdateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Entities.Owners.Ui;

public sealed class OwnerSelectTests : FolderTestContext
{
    [Fact(DisplayName = "Render should display owner identifier without fetching users when details load")]
    public void Render_Should_DisplayOwnerIdentifierWithoutFetchingUsers_When_DetailsLoad()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));

        var owner = component.FindComponent<OwnerSelect>();

        owner.Find("input").GetAttribute("value").ShouldBe(OwnerId.ToString());
        Handler.Requests.ShouldNotContain(request => request.AbsolutePath == "/api/v1/users/select-options");
    }

    [Fact(DisplayName = "SearchAsync should request users when the dropdown opens")]
    public async Task SearchAsync_Should_RequestUsers_When_TheDropdownOpens()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var owner = component.FindComponent<OwnerSelect>();
        var picker = owner.FindComponent<MudAutocomplete<Guid?>>().Instance;
        Handler.Requests.ShouldNotContain(request => request.AbsolutePath == "/api/v1/users/select-options");

        await component.InvokeAsync(picker.OpenMenuAsync);

        Popovers.WaitForAssertion(() => Popovers.FindAll(".mud-list-item")
            .Select(item => item.TextContent.Trim()).ShouldBe(["Я", "north-reader"]));
        Handler.Requests.Select(request => request.AbsolutePath)
            .ShouldContain("/api/v1/users/select-options");
        owner.Find("input").GetAttribute("value").ShouldBe(OwnerId.ToString());
    }

    [Fact(DisplayName = "GetName should keep the ID in the field when a user is selected by name")]
    public async Task GetName_Should_KeepIdInField_When_AUserIsSelectedByName()
    {
        Handler.HasParent = false;
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var owner = component.FindComponent<OwnerSelect>();
        var picker = owner.FindComponent<MudAutocomplete<Guid?>>().Instance;
        await component.InvokeAsync(picker.OpenMenuAsync);

        await Popovers.FindAll(".mud-list-item").Single(item => item.TextContent.Trim() == "Я").ClickAsync(new MouseEventArgs());

        component.Instance.Model.UserId.ShouldBe(UserId);
        owner.Find("input").GetAttribute("value").ShouldBe(UserId.ToString());
        await component.InvokeAsync(picker.OpenMenuAsync);
        Popovers.FindAll(".mud-list-item").Select(item => item.TextContent.Trim()).ShouldBe(["Я", "north-reader"]);
        owner.Find("input").GetAttribute("value").ShouldBe(UserId.ToString());
    }

    [Fact(DisplayName = "SetValueAsync should clear owner when owner selection is cleared")]
    public async Task SetValueAsync_Should_ClearOwner_When_OwnerSelectionIsCleared()
    {
        Handler.HasParent = false;
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var picker = component.FindComponent<OwnerSelect>().FindComponent<MudAutocomplete<Guid?>>().Instance;
        component.Instance.Model.UserId.ShouldBe(OwnerId);

        await component.InvokeAsync(picker.ClearAsync);

        component.Instance.Model.UserId.ShouldBeNull();
        component.Instance.Model.ParentId.ShouldBeNull();
        component.Instance.Model.ParentName.ShouldBeNull();
    }

    [Fact(DisplayName = "LoadOptionsAsync should filter by user name when searching owners")]
    public async Task LoadOptionsAsync_Should_FilterByUserName_When_SearchingOwners()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var picker = component.FindComponent<OwnerSelect>().FindComponent<MudAutocomplete<Guid?>>().Instance;

        var options = await picker.SearchFunc!("reader", Xunit.TestContext.Current.CancellationToken)!;

        options!.Single().ShouldBe(OwnerId);
        var query = HttpUtility.ParseQueryString(Handler.Requests[^1].Query);
        query["search"].ShouldBe("reader");
        query["limit"].ShouldBe("20");
    }

    [Fact(DisplayName = "Render should keep the identifier field when user read permission is missing")]
    public void Render_Should_KeepIdentifierField_When_UserReadPermissionIsMissing()
    {
        Grant(Permissions.PersonalFiles.ReadAll, Permissions.PersonalFiles.UpdateAll);

        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));

        component.FindComponents<OwnerSelect>().ShouldBeEmpty();
        var owner = component.FindComponents<MudTextField<Guid?>>().Single(field => field.Instance.Label == "ID владельца");
        owner.Find("input").GetAttribute("value").ShouldBe(OwnerId.ToString());
        Handler.Requests.ShouldNotContain(request => request.AbsolutePath == "/api/v1/users/select-options");
    }
}
