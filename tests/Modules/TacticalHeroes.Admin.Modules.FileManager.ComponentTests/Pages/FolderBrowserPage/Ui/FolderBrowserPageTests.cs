using System.Net;
using System.Net.Http.Json;
using System.Web;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;

using MudBlazor.Services;

using TacticalHeroes.Admin.Api.DependencyInjection;

using BrowserPage = TacticalHeroes.Admin.Modules.FileManager.Pages.FolderBrowserPage.Ui.FolderBrowserPage;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests.Pages.FolderBrowserPage.Ui;

public sealed class FolderBrowserPageTests : BunitContext
{
    private const string Parent = "45760fc8-9540-46ce-8cdd-25549a00a684";
    private const string Current = "58deb3fa-557e-4b73-8331-702435dfc10a";
    private const string Child = "bb76344d-de0d-40fe-9542-ba2790c315de";

    private readonly FolderHandler _handler = new();

    public FolderBrowserPageTests()
    {
        Services.AddMudServices();
        Services.AddTacticalHeroesApiClient(
            static _ => new Uri("https://api.example.test"),
            static _ => TimeSpan.FromSeconds(30));
        Services.Configure<HttpClientFactoryOptions>("TacticalHeroesApi",
            options => options.HttpMessageHandlerBuilderActions.Add(
                builder => builder.PrimaryHandler = _handler));
        Services.AddFileManagerAdminModule();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact(DisplayName = "Render should link only folders when browsing root")]
    public void Render_Should_LinkOnlyFolders_When_BrowsingRoot()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("/files");

        var component = Render<BrowserPage>();

        component.WaitForAssertion(() =>
        {
            component.Find("[aria-current='page']").TextContent.ShouldBe("Все файлы");
            component.FindAll("a").Single().GetAttribute("href").ShouldBe($"/files?folderId={Child}");
            component.Find(".folder-entry").TextContent.Trim().ShouldBe("Портреты");
            component.Find(".file-entry").TextContent.Trim().ShouldBe("hero.png");
            component.Markup.ShouldContain("Аватар");
            component.FindAll("input[type=file], a[download]").ShouldBeEmpty();
            component.Markup.ShouldNotContain("Фильтры");
            var query = HttpUtility.ParseQueryString(_handler.Requests.Single().Query);
            query["folderId"].ShouldBeNull();
            query["pageNumber"].ShouldBe("1");
        });
    }

    [Fact(DisplayName = "FolderHref should preserve sorting and reset pagination when changing folders")]
    public void FolderHref_Should_PreserveSortingAndResetPagination_When_ChangingFolders()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo(
            $"/files?folderId={Current}&page=2&pageSize=25&sort=-type&sort=name");

        var component = Render<BrowserPage>();

        component.WaitForAssertion(() =>
        {
            const string options = "pageSize=25&sort=-type&sort=name";
            var query = HttpUtility.ParseQueryString(_handler.Requests.Single().Query);
            query["folderId"].ShouldBe(Current);
            query["pageNumber"].ShouldBe("2");
            query["pageSize"].ShouldBe("25");
            query.GetValues("Fields").ShouldBe(["type:desc", "name:asc"]);
            component.FindAll("nav li").Select(item => item.TextContent.Trim())
                .ShouldBe(["Все файлы", "Материалы", "Герои"]);
            component.Find("nav [aria-current='page']").TextContent.ShouldBe("Герои");
            component.FindAll("nav li a").Select(link => link.GetAttribute("href"))
                .ShouldBe([$"/files?{options}", $"/files?folderId={Parent}&{options}"]);
            component.Find("[aria-label='На уровень выше']").GetAttribute("href")
                .ShouldBe($"/files?folderId={Parent}&{options}");
            component.Find(".folder-entry").GetAttribute("href").ShouldBe($"/files?folderId={Child}&{options}");
        });
    }

    [Fact(DisplayName = "Render should keep navigation available when folder is empty")]
    public void Render_Should_KeepNavigationAvailable_When_FolderIsEmpty()
    {
        var navigation = Services.GetRequiredService<NavigationManager>();
        var component = Render<BrowserPage>();
        component.WaitForElement(".file-entry");

        navigation.NavigateTo($"/files?folderId={Parent}");

        component.WaitForAssertion(() =>
        {
            component.Markup.ShouldContain("Папка пуста");
            component.Markup.ShouldNotContain("hero.png");
            component.Find("nav [aria-current='page']").TextContent.ShouldBe("Материалы");
            component.Find("[aria-label='На уровень выше']").GetAttribute("href").ShouldBe("/files");
        });
    }

    [Theory(DisplayName = "Render should offer root without requesting contents when folder id is invalid")]
    [InlineData("invalid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void Render_Should_OfferRootWithoutRequestingContents_When_FolderIdIsInvalid(string folderId)
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo($"/files?folderId={folderId}");

        var component = Render<BrowserPage>();

        component.Markup.ShouldContain("Некорректный адрес папки");
        component.Find("nav a").GetAttribute("href").ShouldBe("/files");
        _handler.Requests.ShouldBeEmpty();
    }

    [Theory(DisplayName = "Render should report incomplete data when required folder fields are missing")]
    [InlineData("""{"breadcrumbs":[]}""")]
    [InlineData("""{"contents":{"items":[]}}""")]
    [InlineData("""{"breadcrumbs":[],"contents":{}}""")]
    public void Render_Should_ReportIncompleteData_When_RequiredFolderFieldsAreMissing(string json)
    {
        _handler.IncompleteResponse = json;
        Services.GetRequiredService<NavigationManager>().NavigateTo($"/files?folderId={Current}");

        var component = Render<BrowserPage>();

        component.WaitForAssertion(() =>
        {
            component.Markup.ShouldContain("API вернул неполные данные папки.");
            component.Markup.ShouldNotContain("Папка пуста");
            component.Find("nav a").GetAttribute("href").ShouldBe("/files");
        });
    }

    [Fact(DisplayName = "Render should restore contents and breadcrumbs when failed request is retried")]
    public void Render_Should_RestoreContentsAndBreadcrumbs_When_FailedRequestIsRetried()
    {
        _handler.Fail = true;
        Services.GetRequiredService<NavigationManager>().NavigateTo($"/files?folderId={Current}");
        var component = Render<BrowserPage>();
        component.WaitForAssertion(() => component.Markup.ShouldContain("Папка не найдена или недоступна."));
        _handler.Fail = false;

        component.FindAll("button").Single(button => button.TextContent.Contains("Повторить", StringComparison.Ordinal)).Click();

        component.WaitForAssertion(() =>
        {
            component.Find("nav [aria-current='page']").TextContent.ShouldBe("Герои");
            component.Markup.ShouldContain("hero.png");
            component.Markup.ShouldNotContain("Папка не найдена или недоступна.");
            _handler.Requests.Count.ShouldBe(2);
        });
    }

    [Theory(DisplayName = "FormatSize should distinguish files from folders when sizes are shown")]
    [InlineData(0, "0 Б")]
    [InlineData(512, "512 Б")]
    [InlineData(2048, "2 КБ")]
    [InlineData(1048576, "1 МБ")]
    public void FormatSize_Should_DistinguishFilesFromFolders_When_SizesAreShown(long bytes, string expected)
    {
        _handler.Size = bytes;

        var component = Render<BrowserPage>();

        component.WaitForAssertion(() =>
            component.FindAll(".file-size").Select(cell => cell.TextContent).ShouldBe(["—", expected]));
    }

    private sealed class FolderHandler : HttpMessageHandler
    {
        public List<Uri> Requests { get; } = [];
        public bool Fail { get; set; }
        public string? IncompleteResponse { get; set; }
        public long Size { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            request.Method.ShouldBe(HttpMethod.Get);
            request.RequestUri!.AbsolutePath.ShouldBe("/api/v1/folders/contents");
            Requests.Add(request.RequestUri);
            if (IncompleteResponse is not null)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(IncompleteResponse, System.Text.Encoding.UTF8, "application/json"),
                });
            }

            if (Fail)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)
                {
                    Content = JsonContent.Create(new { status = 404, detail = "Folder not found." }),
                });
            }

            var query = HttpUtility.ParseQueryString(request.RequestUri.Query);
            string? folderId = query["folderId"];
            List<object> breadcrumbs = [];
            if (folderId is not null)
            {
                breadcrumbs.Add(new { id = Parent, name = "Материалы" });
            }

            if (folderId == Current)
            {
                breadcrumbs.Add(new { id = Current, name = "Герои" });
            }

            object[] items = folderId == Parent ? [] :
            [
                new { id = Child, name = "Портреты", isFolder = true, type = "Avatar", typeDisplayName = "Аватар" },
                new { id = Guid.NewGuid(), name = "hero.png", isFolder = false, type = "Avatar", typeDisplayName = "Аватар", size = Size },
            ];
            var contents = new
            {
                items,
                pageNumber = int.Parse(query["pageNumber"]!),
                pageSize = int.Parse(query["pageSize"]!),
                totalCount = items.Length,
                totalPages = items.Length == 0 ? 0 : 1,
            };

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { breadcrumbs, contents }),
            });
        }
    }
}
