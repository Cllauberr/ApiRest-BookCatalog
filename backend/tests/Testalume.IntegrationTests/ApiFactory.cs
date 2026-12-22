using api_rest.Modules.Identity;
using api_rest.Persistence.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Testalume.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public string ConnectionString { get; } = TestDatabase.ConnectionString();

    public RecordingEmailSender Emails { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("TESTALUME_DATABASE_CONNECTIONSTRING", ConnectionString);
        builder.UseSetting("SecurityKey", new string('t', 48));
        builder.UseSetting("RateLimiting:IdentityPerMinute", IdentityRequestsPerMinute.ToString());
        builder.ConfigureTestServices(services => services.AddSingleton<IAccountEmailSender>(Emails));
    }

    protected virtual int IdentityRequestsPerMinute => 100_000;

    public virtual async Task InitializeAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.EnsureDeletedAsync();
        await context.Database.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync() => await DisposeAsync();
}

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}

internal static class TestDatabase
{
    public static string ConnectionString()
    {
        var connectionString = Environment.GetEnvironmentVariable("TESTALUME_TEST_DATABASE_CONNECTIONSTRING");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set TESTALUME_TEST_DATABASE_CONNECTIONSTRING to an isolated PostgreSQL test database.");
        }

        // Os testes apagam e recriam o banco, por isso o nome é fixo.
        if (new NpgsqlConnectionStringBuilder(connectionString).Database != "testalume_integration_tests")
        {
            throw new InvalidOperationException(
                "Integration tests may only use the testalume_integration_tests database.");
        }

        return connectionString;
    }
}
