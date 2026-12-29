using System.Web;

using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.Folders.Model;

using UpdateFolder = TacticalHeroes.Admin.Modules.FileManager.Pages.UpdateFolderPage.Ui.UpdateFolderPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Entities.Folders.Ui;

public sealed class FolderOwnerPickerTests : FolderTestContext
{
    [Fact(DisplayName = "OnParametersSetAsync should load owner label when user details are accessible")]
    public void OnParametersSetAsync_Should_LoadOwnerLabel_When_UserDetailsAreAccessible()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));

        component.WaitForAssertion(() => component.Markup.ShouldContain("reader@example.test"));
        Handler.Requests[^1].AbsolutePath.ShouldBe("/api/v1/users/" + OwnerId);
    }

    [Fact(DisplayName = "SearchAsync should filter by email when searching owners")]
    public async Task SearchAsync_Should_FilterByEmail_When_SearchingOwners()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var picker = component.FindComponents<MudAutocomplete<FolderOption>>()
            .Single(field => field.Instance.Label == "Владелец").Instance;

        var options = await picker.SearchFunc!("reader", Xunit.TestContext.Current.CancellationToken)!;

        options!.Single().Name.ShouldBe("reader@example.test");
        HttpUtility.ParseQueryString(Handler.Requests[^1].Query)["email"].ShouldBe("reader");
    }

    [Fact(DisplayName = "SelectAsync should notify form when owner is selected")]
    public async Task SelectAsync_Should_NotifyForm_When_OwnerIsSelected()
    {
        var component = Render<UpdateFolder>(parameters => parameters.Add(page => page.Id, FolderId));
        var picker = component.FindComponents<MudAutocomplete<FolderOption>>()
            .Single(field => field.Instance.Label == "Владелец").Instance;

        await component.InvokeAsync(() => picker.ValueChanged.InvokeAsync(new() { Id = UserId, Name = "Me" }));

        component.Instance.Model.UserId.ShouldBe(UserId);
    }
}
