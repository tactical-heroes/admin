using Microsoft.Extensions.DependencyInjection;
using Microsoft.Kiota.Abstractions;

using TacticalHeroes.Admin.Api.DependencyInjection;
using TacticalHeroes.Admin.Api.Generated;

namespace TacticalHeroes.Admin.Api.UnitTests.Generated;

public sealed class FileManagerRequestTests
{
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
            body.AddOrReplacePart("Type", "text/plain", "Avatar");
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

    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddTacticalHeroesApiClient(
            static _ => new Uri("https://api.example.test"),
            static _ => TimeSpan.FromSeconds(30));

        return services.BuildServiceProvider();
    }
}
