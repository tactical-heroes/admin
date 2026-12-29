using System.Reflection;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace TacticalHeroes.Admin.ArchitectureTests;

public sealed class RouteStateConventionTests
{
    [Fact(DisplayName = "Routing should include every module when the host registers additional assemblies")]
    public void Routing_Should_IncludeEveryModule_When_TheHostRegistersAdditionalAssemblies()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        string source = Path.Combine(RepositoryPaths.FindRoot(), "src");
        var moduleProjects = Directory.EnumerateDirectories(Path.Combine(source, "Modules"), "TacticalHeroes.Admin.Modules.*")
            .Select(Path.GetFileName)
            .Order();
        var modules = Assembly.Load("TacticalHeroes.Admin.Client")
            .GetType("TacticalHeroes.Admin.Client.App.Composition.AdminModules", throwOnError: true)!;
        string program = File.ReadAllText(Path.Combine(source, "TacticalHeroes.Admin", "Program.cs"));

        var assemblies = (IReadOnlyList<Assembly>)modules.GetProperty("Assemblies")!.GetValue(null)!;
        var registration = CSharpSyntaxTree.ParseText(program, cancellationToken: cancellationToken)
            .GetRoot(cancellationToken).DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Single(call => call.Expression is MemberAccessExpressionSyntax
            { Name.Identifier.ValueText: "AddAdditionalAssemblies" });

        assemblies.Select(assembly => assembly.GetName().Name).Order().ShouldBe(moduleProjects);
        registration.ArgumentList.DescendantNodes().OfType<SpreadElementSyntax>()
            .Select(spread => spread.Expression.ToString())
            .ShouldContain("AdminModules.Assemblies");
    }

    [Fact(DisplayName = "ListPages should use query parameters when list state is defined")]
    public void ListPages_Should_UseQueryParameters_When_ListStateIsDefined()
    {
        string repositoryRoot = RepositoryPaths.FindRoot();
        IReadOnlyDictionary<string, string[]> expectedQueries =
            new Dictionary<string, string[]>(StringComparer.Ordinal)
            {
                ["src/TacticalHeroes.Admin.Shared/Ui/Lists/MudPagedListComponentBase.cs"] =
                    ["page", "pageSize", "sort"],
            };
        List<string> violations = [];

        foreach ((string relativePath, string[] queryNames) in expectedQueries)
        {
            string sourcePath = Path.Combine(
                repositoryRoot,
                relativePath.Replace('/', Path.DirectorySeparatorChar));
            string source = File.ReadAllText(sourcePath);

            foreach (string queryName in queryNames)
            {
                if (!source.Contains(
                        $"[SupplyParameterFromQuery(Name = \"{queryName}\")]",
                        StringComparison.Ordinal))
                {
                    violations.Add($"{relativePath}: {queryName}");
                }
            }
        }

        violations.ShouldBeEmpty();
    }
}
