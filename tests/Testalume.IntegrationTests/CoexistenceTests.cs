using System.Net;
using System.Net.Http.Headers;
using api_rest.Domain.Models;
using api_rest.Util;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Testalume.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class CoexistenceTests(ApiFactory factory)
{
    [Fact]
    public async Task LegacyAndTestalumeTokensAreNotInterchangeable()
    {
        var user = await factory.CreateUserAsync();
        using var testalumeClient = user.Client;
        using var legacyClient = factory.CreateClient();
        var configuration = factory.Services.GetRequiredService<IConfiguration>();
        var legacyToken = CryptoFunctions.GenerateToken(configuration, new User { Id = 1, Login = "legacy" });
        legacyClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", legacyToken);

        Assert.Equal(HttpStatusCode.OK, (await legacyClient.GetAsync("/api/Category")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await testalumeClient.GetAsync("/api/v1/identity/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await legacyClient.GetAsync("/api/v1/identity/me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await testalumeClient.GetAsync("/api/Category")).StatusCode);
    }
}
