using Xunit;

namespace QuerySenseApp.Tests;

/// <summary>
/// Guards the layer rules by scanning the using directives of each layer's source files.
/// Dependencies point inward: Api -> Infrastructure -> Application -> Domain.
/// </summary>
public class ArchitectureTests
{
    private static string ProjectRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "QuerySenseApp", "QuerySenseApp.csproj")))
            dir = dir.Parent;
        return Path.Combine(dir!.FullName, "QuerySenseApp");
    }

    private static List<string> Violations(string layer, string[] forbiddenPrefixes)
    {
        var found = new List<string>();
        foreach (var file in Directory.GetFiles(Path.Combine(ProjectRoot(), layer), "*.cs", SearchOption.AllDirectories))
        {
            foreach (var line in File.ReadLines(file).Select(l => l.Trim()).Where(l => l.StartsWith("using ") && l.EndsWith(";")))
            {
                var ns = line[6..^1].Trim();
                if (forbiddenPrefixes.Any(p => ns == p || ns.StartsWith(p + ".")))
                    found.Add($"{Path.GetFileName(file)}: {line}");
            }
        }
        return found;
    }

    private static readonly string[] Frameworks =
    {
        "Microsoft.EntityFrameworkCore", "Microsoft.SemanticKernel", "Microsoft.AspNetCore"
    };

    [Fact]
    public void Domain_depends_on_nothing_else_in_the_app()
    {
        var forbidden = new[] { "QuerySenseApp.Application", "QuerySenseApp.Infrastructure", "QuerySenseApp.Api" }.Concat(Frameworks).ToArray();
        Assert.Empty(Violations("Domain", forbidden));
    }

    [Fact]
    public void Application_depends_only_on_the_domain()
    {
        var forbidden = new[] { "QuerySenseApp.Infrastructure", "QuerySenseApp.Api" }.Concat(Frameworks).ToArray();
        Assert.Empty(Violations("Application", forbidden));
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_the_api_layer()
    {
        Assert.Empty(Violations("Infrastructure", new[] { "QuerySenseApp.Api", "Microsoft.AspNetCore.Mvc" }));
    }
}
