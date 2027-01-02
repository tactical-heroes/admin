using MudBlazor;

using TacticalHeroes.Admin.Modules.FileManager.Entities.FileTypes.Ui;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Entities.FileTypes.Ui;

public sealed class FileTypeSelectTests : FolderTestContext
{
    [Fact(DisplayName = "OnInitializedAsync should load types when items are omitted")]
    public void OnInitializedAsync_Should_LoadTypes_When_ItemsAreOmitted()
    {
        Handler.FileTypes = ["Archive"];

        var component = Render<FileTypeSelect>();

        component.WaitForAssertion(() => component.Instance.LoadedItems!.Single().Id.ShouldBe("Archive"));
        Handler.Requests.Single().AbsolutePath.ShouldBe("/api/v1/files/types");
    }

    [Fact(DisplayName = "GetDisplayName should render the catalog label when type is selected")]
    public void GetDisplayName_Should_RenderCatalogLabel_When_TypeIsSelected()
    {
        var component = Render<FileTypeSelect>(parameters => parameters
            .Add(select => select.Items, [new() { Id = "Archive", Name = "Archive storage" }])
            .Add(select => select.Value, "Archive"));

        component.FindComponent<MudSelect<string>>().Instance.ToStringFunc!("Archive").ShouldBe("Archive storage");
        Handler.Requests.ShouldBeEmpty();
    }

    [Fact(DisplayName = "ApplyDefaultAsync should select a catalog code when default is enabled")]
    public void ApplyDefaultAsync_Should_SelectCatalogCode_When_DefaultIsEnabled()
    {
        Handler.FileTypes = ["Archive"];
        string? selected = null;

        var component = Render<FileTypeSelect>(parameters => parameters
            .Add(select => select.UseFirstAsDefault, true)
            .Add(select => select.ValueChanged, value => selected = value));

        component.WaitForAssertion(() => selected.ShouldBe("Archive"));
    }

    [Fact(DisplayName = "LoadAsync should reload types when retry succeeds")]
    public void LoadAsync_Should_ReloadTypes_When_RetrySucceeds()
    {
        Handler.FailFileTypes = true;
        var component = Render<FileTypeSelect>();
        component.WaitForAssertion(() => component.Instance.LoadError.ShouldNotBeNullOrWhiteSpace());

        Handler.FailFileTypes = false;
        component.FindAll("button").Single(button => button.TextContent.Trim() == "Повторить").Click();

        component.WaitForAssertion(() =>
        {
            component.Instance.LoadError.ShouldBeNull();
            component.Instance.LoadedItems.ShouldNotBeEmpty();
        });
    }
}
