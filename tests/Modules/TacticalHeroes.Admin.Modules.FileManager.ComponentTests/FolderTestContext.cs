using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;

using MudBlazor;
using MudBlazor.Services;

using TacticalHeroes.Admin.Api.DependencyInjection;

namespace TacticalHeroes.Admin.Modules.FileManager.ComponentTests;

public abstract class FolderTestContext : BunitContext
{
    protected static readonly Guid UserId = Guid.NewGuid();
    protected static readonly Guid OwnerId = Guid.NewGuid();
    protected static readonly Guid ParentId = Guid.NewGuid();
    protected static readonly Guid FolderId = Guid.NewGuid();

    protected FolderHandler Handler { get; } = new();

    protected Bunit.TestDoubles.BunitAuthorizationContext Authorization { get; }

    protected IRenderedComponent<MudPopoverProvider> Popovers { get; }

    protected NavigationManager Navigation => Services.GetRequiredService<NavigationManager>();

    protected FolderTestContext()
    {
        Services.AddMudServices();
        Authorization = AddAuthorization();
        Authorization.SetAuthorized("Administrator");
        Grant([.. Permissions.All, "identity.users.read"]);
        Services.AddTacticalHeroesApiClient(
            static _ => new Uri("https://api.example.test"),
            static _ => TimeSpan.FromSeconds(30));
        Services.Configure<HttpClientFactoryOptions>("TacticalHeroesApi",
            options => options.HttpMessageHandlerBuilderActions.Add(
                builder => builder.PrimaryHandler = Handler));
        Services.AddFileManagerAdminModule();
        JSInterop.Mode = JSRuntimeMode.Loose;
        Popovers = Render<MudPopoverProvider>();
    }

    protected static MudAutocomplete<Guid?> ParentPicker(IRenderedComponent<IComponent> component) =>
        component.FindComponents<MudAutocomplete<Guid?>>()
            .Single(field => field.Instance.Label == "Родительская папка").Instance;

    protected void Grant(params string[] permissions)
    {
        Authorization.SetClaims([new Claim("sub", UserId.ToString()),
            .. permissions.Select(code => new Claim("permission", code))]);
    }

    protected sealed class FolderHandler : HttpMessageHandler
    {
        public List<Uri> Requests { get; } = [];

        public bool Fail { get; set; }

        public bool Empty { get; set; }

        public HttpMethod? WriteMethod { get; private set; }

        public JsonElement Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = request.RequestUri!;
            Requests.Add(uri);
            if (Fail)
            {
                return Json(new { status = 400, detail = "Request failed." }, HttpStatusCode.BadRequest);
            }

            if (request.Method != HttpMethod.Get)
            {
                WriteMethod = request.Method;
                if (request.Method == HttpMethod.Delete)
                {
                    Empty = true;
                    return new HttpResponseMessage(HttpStatusCode.Accepted);
                }

                Body = await request.Content!.ReadFromJsonAsync<JsonElement>(cancellationToken);
                return request.Method == HttpMethod.Post
                    ? Json(new { id = FolderId }, HttpStatusCode.Created)
                    : new HttpResponseMessage(HttpStatusCode.NoContent);
            }

            var folder = new
            {
                id = FolderId,
                name = "Letters",
                allowedFileType = "Personal",
                allowedFileTypeDisplayName = "Personal storage",
                parentId = ParentId,
                parentName = "Papers"
            };
            if (uri.AbsolutePath == "/api/v1/folders/" + FolderId)
            {
                return Json(new
                {
                    folder.id,
                    folder.name,
                    folder.allowedFileType,
                    folder.allowedFileTypeDisplayName,
                    folder.parentId,
                    folder.parentName,
                    userId = OwnerId
                });
            }

            if (uri.AbsolutePath == "/api/v1/users/select-options")
            {
                return Json(new[] { new { id = OwnerId, name = "north-reader" } });
            }

            if (uri.AbsolutePath == "/api/v1/folders/select-options")
            {
                return Json(new[] { new { folder.id, folder.name }, new { id = ParentId, name = "Papers" } });
            }

            uri.AbsolutePath.ShouldBe("/api/v1/folders");
            return Empty
                ? Page([])
                : Page([folder, new { id = ParentId, name = "Papers", folder.allowedFileType, folder.allowedFileTypeDisplayName }]);
        }

        private static HttpResponseMessage Page(object[] items) =>
            Json(new { items, pageNumber = 1, pageSize = 10, totalCount = items.Length, totalPages = 1 });

        private static HttpResponseMessage Json(object value, HttpStatusCode status = HttpStatusCode.OK) =>
            new(status) { Content = JsonContent.Create(value) };
    }
}
