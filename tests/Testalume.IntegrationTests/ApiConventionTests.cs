using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Testalume.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class ApiConventionTests(ApiFactory factory)
{
    [Fact]
    public async Task Unknown_route_returns_problem_details_with_code_and_trace()
    {
        var response = await factory.CreateClient().GetAsync("/api/v1/does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("not_found", problem.GetProperty("code").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
    }
}
