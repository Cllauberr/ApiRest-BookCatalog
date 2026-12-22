using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using api_rest.Domain.Models;
using api_rest.Infrastructure.Persistence;
using api_rest.Persistence.Context;
using api_rest.Util;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ApiRest.IntegrationTests;

public sealed class LegacyApiTests
{
    [Theory]
    [InlineData("/api/Category")]
    [InlineData("/api/Product")]
    public async Task CatalogEndpointsRequireAuthentication(string path)
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task InvalidLoginIsRejected()
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Authentication/login", new
        {
            login = "unknown",
            password = "invalid"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task NewLegacyDatabaseHasNoDefaultAccounts()
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.False(await context.Users.AnyAsync());
    }

    [Fact]
    public async Task ExistingUsersSurviveLegacyMigration()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options;
        await using var context = new AppDbContext(options);
        var migrator = context.GetService<IMigrator>();
        await migrator.MigrateAsync("20261207171613_InitialSqliteSchema");

        var hash = PasswordHasher.HashPassword("integration-only-passphrase");
        context.Users.Add(new User { Id = 42, Login = "existing-user", Password = hash });
        await context.SaveChangesAsync();
        await migrator.MigrateAsync();
        context.ChangeTracker.Clear();

        var user = await context.Users.SingleAsync();
        Assert.Equal(42, user.Id);
        Assert.Equal("existing-user", user.Login);
        Assert.Equal(hash, user.Password);
    }

    [Fact]
    public async Task ConfiguredDevelopmentUserIsCreatedOnlyOnce()
    {
        await using var factory = new LegacyApiFactory(enableLegacyBootstrap: true);
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/Authentication/login", new
        {
            login = LegacyApiFactory.BootstrapLogin,
            password = LegacyApiFactory.BootstrapPassword
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var user = await context.Users.SingleAsync();
        var originalHash = user.Password;
        await scope.ServiceProvider.GetRequiredService<LegacyUserBootstrap>().CreateIfConfiguredAsync();
        Assert.Equal(originalHash, (await context.Users.SingleAsync()).Password);
    }

    [Fact]
    public async Task BootstrapRejectsLoginThatCannotAuthenticate()
    {
        await using var factory = new LegacyApiFactory(enableLegacyBootstrap: true, bootstrapLogin: new string('x', 21));

        var exception = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Contains("up to 20 characters", exception.Message);
    }

    [Fact]
    public async Task BootstrapIsNotAllowedOutsideDevelopment()
    {
        await using var factory = new LegacyApiFactory(enableLegacyBootstrap: true, environment: "Production");

        var exception = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Contains("only in Development", exception.Message);
    }

    [Fact]
    public async Task TestalumeRoutesAreUnavailableWhenDisabled()
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/resources");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task TestalumeCannotReuseLegacySigningKey()
    {
        await using var factory = new LegacyApiFactory(enableTestalumeWithSameKey: true);

        var exception = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Contains("differ from the legacy signing key", exception.Message);
    }

    [Fact]
    public async Task AuthenticatedClientCanCreateAndReadCategory()
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateAuthenticatedClient();

        var created = await client.PostAsJsonAsync("/api/Category", new { name = "Test category" });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        var category = await created.Content.ReadFromJsonAsync<CategoryResult>();
        Assert.NotNull(category);
        Assert.Equal("Test category", category.Name);

        var fetched = await client.GetFromJsonAsync<CategoryResult>(created.Headers.Location);
        Assert.NotNull(fetched);
        Assert.Equal(category, fetched);
    }

    [Fact]
    public async Task AuthenticatedClientCanReadSeededProducts()
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/Product");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<ProductResult>>();
        Assert.NotNull(products);
        Assert.Contains(products, product => product.Id == 100);
    }

    [Fact]
    public async Task InvalidCategoryReturnsValidationProblem()
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync("/api/Category", new { name = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var problem = await response.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.NotNull(problem);
        Assert.True(problem.RootElement.GetProperty("errors").TryGetProperty("Name", out _));
    }

    [Fact]
    public async Task LegacyCategoryKeepsAcceptingUnknownJsonProperties()
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync("/api/Category", new { name = "Test category", extra = true });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task MissingCategoryReturnsNotFoundProblem()
    {
        await using var factory = new LegacyApiFactory();
        using var client = factory.CreateAuthenticatedClient();

        var response = await client.GetAsync("/api/Category/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var problem = await response.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.NotNull(problem);
        Assert.Equal(404, problem.RootElement.GetProperty("status").GetInt32());
    }

    private sealed record CategoryResult(int Id, string Name);
    private sealed record ProductResult(int Id);
}

internal sealed class LegacyApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly bool _enableTestalumeWithSameKey;
    private readonly bool _enableLegacyBootstrap;
    private readonly string _bootstrapLogin;
    private readonly string _environment;

    public const string BootstrapLogin = "bootstrap.test";
    public const string BootstrapPassword = "integration-only-passphrase";

    public LegacyApiFactory(
        bool enableTestalumeWithSameKey = false,
        bool enableLegacyBootstrap = false,
        string bootstrapLogin = BootstrapLogin,
        string environment = "Development")
    {
        _enableTestalumeWithSameKey = enableTestalumeWithSameKey;
        _enableLegacyBootstrap = enableLegacyBootstrap;
        _bootstrapLogin = bootstrapLogin;
        _environment = environment;
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(_environment);
        builder.UseSetting("SecurityKey", new string('t', 48));
        builder.UseSetting("Issuer", "test-issuer");
        builder.UseSetting("Audience", "test-audience");
        builder.UseSetting("LegacyBootstrap:Enabled", _enableLegacyBootstrap.ToString());
        if (_enableLegacyBootstrap)
        {
            builder.UseSetting("LegacyBootstrap:Login", _bootstrapLogin);
            builder.UseSetting("LegacyBootstrap:Password", BootstrapPassword);
        }
        if (_enableTestalumeWithSameKey)
        {
            builder.UseSetting("Testalume:Enabled", "true");
            builder.UseSetting("Testalume:Jwt:SecurityKey", new string('t', 48));
        }
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    public HttpClient CreateAuthenticatedClient()
    {
        var client = CreateClient();
        var configuration = Services.GetRequiredService<IConfiguration>();
        var token = CryptoFunctions.GenerateToken(configuration, new User { Id = 1, Login = "test" });
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
