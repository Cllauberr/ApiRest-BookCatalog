using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Testalume.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed partial class OpenApiContractTests(ApiFactory factory)
{
    [Fact]
    public void Implemented_routes_match_the_openapi_contract()
    {
        var endpoints = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null)
            .Where(e => e.RoutePattern.RawText!.TrimStart('/').StartsWith("api/v1/", StringComparison.Ordinal))
            .SelectMany(e => e.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods
                .Select(method => $"{method} /{RouteConstraint().Replace(e.RoutePattern.RawText!.TrimStart('/'), "}")}"))
            .Order()
            .ToList();

        Assert.Equal(DocumentedOperations(), endpoints);
    }

    private static List<string> DocumentedOperations()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "contracts")))
        {
            directory = directory.Parent;
        }

        var operations = new List<string>();
        var path = string.Empty;
        foreach (var line in File.ReadLines(Path.Combine(directory!.FullName, "contracts", "testalume-api-v1.draft.yaml")))
        {
            if (line.StartsWith("  /api/", StringComparison.Ordinal))
            {
                path = line.Trim().TrimEnd(':');
            }
            else if (path.Length > 0 && Method().Match(line) is { Success: true } method)
            {
                operations.Add($"{method.Groups[1].Value.ToUpperInvariant()} {path}");
            }
            else if (line == "components:")
            {
                break;
            }
        }

        return operations.Order().ToList();
    }

    [GeneratedRegex(@":[^{}]*(\([^)]*\))?\}")]
    private static partial Regex RouteConstraint();

    [GeneratedRegex("^    (get|post|put|delete|patch):$")]
    private static partial Regex Method();
}
