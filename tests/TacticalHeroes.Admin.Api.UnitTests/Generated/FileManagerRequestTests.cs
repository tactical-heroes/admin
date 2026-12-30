using System.Net;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text.Json;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Serialization.Json;

using TacticalHeroes.Admin.Api.DependencyInjection;
using TacticalHeroes.Admin.Api.Generated;
using TacticalHeroes.Admin.Api.Generated.Models;

namespace TacticalHeroes.Admin.Api.UnitTests.Generated;

public sealed class FileManagerRequestTests
{
    [Fact(DisplayName = "GetObjectValue should parse file type and status when reading file details")]
    public void GetObjectValue_Should_ParseFileTypeAndStatus_When_ReadingFileDetails()
    {
        using var payload = JsonDocument.Parse("""{"type":"Avatar","status":"Ready"}""");
        var node = new JsonParseNode(payload.RootElement);

        var details = node.GetObjectValue(GetFileDetailsResponse.CreateFromDiscriminatorValue);

        details.ShouldNotBeNull();
        details.Type.ShouldBe(FileType.Avatar);
        details.Status.ShouldBe(FileStatus.Ready);
    }

    [Theory(DisplayName = "ToPostRequestInformation should serialize file and folder when creating a file")]
    [InlineData(false, "/api/v1/files")]
    [InlineData(true, "/api/v1/files/personal")]
    public async Task ToPostRequestInformation_Should_SerializeFileAndFolder_When_CreatingAFile(
        bool personal,
        string expectedPath)
    {
        await using var provider = CreateProvider();
        var files = provider.GetRequiredService<TacticalHeroesApiClient>().Api.V1.Files;
        await using var content = new MemoryStream("file contents"u8.ToArray());
        string folderId = Guid.NewGuid().ToString("D");
        var body = new MultipartBody();
        body.AddOrReplacePart("File", "text/plain", content, "notes.txt");
        body.AddOrReplacePart("FolderId", "text/plain", folderId);
        if (!personal)
        {
            body.AddOrReplacePart("Type", "text/plain", nameof(FileType.Avatar));
        }

        var request = personal
            ? files.Personal.ToPostRequestInformation(body)
            : files.ToPostRequestInformation(body);
        using var reader = new StreamReader(request.Content!);
        string payload = await reader.ReadToEndAsync(TestContext.Current.CancellationToken);

        request.URI.AbsolutePath.ShouldBe(expectedPath);
        request.Headers["Content-Type"].Single().ShouldStartWith("multipart/form-data; boundary=");
        payload.ShouldContain("name=\"File\"; filename=\"notes.txt\"");
        payload.ShouldContain("file contents");
        payload.ShouldContain("name=\"FolderId\"");
        payload.ShouldContain(folderId);
    }

    [Fact(DisplayName = "GetAsync should request and return binary content when downloading a file")]
    public async Task GetAsync_Should_RequestAndReturnBinaryContent_When_DownloadingAFile()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        byte[] bytes = [0, 1, 128, 255];
        var handler = new DownloadHandler(bytes);
        await using var provider = CreateProvider(handler);
        var files = provider.GetRequiredService<TacticalHeroesApiClient>().Api.V1.Files;
        var id = Guid.NewGuid();

        await using var stream = await files[id].Download.GetAsync(cancellationToken: cancellationToken);
        await using var buffer = new MemoryStream();
        await stream!.CopyToAsync(buffer, cancellationToken);

        handler.Path.ShouldBe($"/api/v1/files/{id:D}/download");
        handler.Accept.ShouldContain(MediaTypeNames.Application.Octet);
        buffer.ToArray().ShouldBe(bytes);
    }

    private static ServiceProvider CreateProvider(HttpMessageHandler? handler = null)
    {
        var services = new ServiceCollection();
        services.AddTacticalHeroesApiClient(
            static _ => new Uri("https://api.example.test"),
            static _ => TimeSpan.FromSeconds(30));

        if (handler is not null)
        {
            services.Configure<HttpClientFactoryOptions>("TacticalHeroesApi",
                options => options.HttpMessageHandlerBuilderActions.Add(
                    builder => builder.PrimaryHandler = handler));
        }

        return services.BuildServiceProvider();
    }

    private sealed class DownloadHandler(byte[] bytes) : HttpMessageHandler
    {
        public string? Path { get; private set; }

        public string[] Accept { get; private set; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Path = request.RequestUri?.AbsolutePath;
            Accept = [.. request.Headers.Accept.Select(value => value.MediaType!)];
            var content = new ByteArrayContent(bytes);
            content.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Octet);

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                RequestMessage = request,
                Content = content,
            });
        }
    }
}
