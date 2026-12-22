using api_rest.Modules.Identity;
using api_rest.Persistence.Context;
using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace Testalume.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _database = $"testalume_e2e_{Guid.NewGuid():N}";
    private readonly SqliteConnection _legacyConnection = new("Data Source=:memory:");
    private string? _adminConnectionString;
    private bool _created;

    public RecordingEmailSender Emails { get; } = new();
    public string ConnectionString { get; private set; } = string.Empty;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Testalume:Enabled", "true");
        builder.UseSetting("LegacyBootstrap:Enabled", "false");
        builder.UseSetting("ConnectionStrings:Testalume", ConnectionString);
        builder.UseSetting("SecurityKey", new string('l', 48));
        builder.UseSetting("Testalume:Jwt:SecurityKey", new string('t', 48));
        builder.UseSetting("RateLimiting:IdentityPerMinute", IdentityRequestsPerMinute.ToString());
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_legacyConnection));
            services.AddSingleton<IAccountEmailSender>(Emails);
        });
    }

    protected virtual int IdentityRequestsPerMinute => 100_000;

    public async Task InitializeAsync()
    {
        _adminConnectionString = Environment.GetEnvironmentVariable("TESTALUME_TEST_ADMIN_CONNECTIONSTRING")
            ?? throw new InvalidOperationException("Set TESTALUME_TEST_ADMIN_CONNECTIONSTRING to a PostgreSQL connection with CREATE DATABASE permission.");
        var connection = new NpgsqlConnectionStringBuilder(_adminConnectionString)
        {
            Database = _database,
            Pooling = false
        };
        ConnectionString = connection.ConnectionString;
        await _legacyConnection.OpenAsync();

        try
        {
            await using var admin = new NpgsqlConnection(_adminConnectionString);
            await admin.OpenAsync();
            await using var create = new NpgsqlCommand($"CREATE DATABASE \"{_database}\"", admin);
            await create.ExecuteNonQueryAsync();
            _created = true;

            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<TestalumeDbContext>();
            await context.Database.MigrateAsync();
        }
        catch
        {
            await DisposeAsync();
            throw;
        }
    }

    public override async ValueTask DisposeAsync()
    {
        try
        {
            await base.DisposeAsync();
        }
        finally
        {
            try
            {
                await _legacyConnection.DisposeAsync();
            }
            finally
            {
                if (_created)
                {
                    await using var admin = new NpgsqlConnection(_adminConnectionString);
                    await admin.OpenAsync();
                    await using var drop = new NpgsqlCommand($"DROP DATABASE \"{_database}\" WITH (FORCE)", admin);
                    await drop.ExecuteNonQueryAsync();
                    _created = false;
                }
            }
        }
    }

    async Task IAsyncLifetime.DisposeAsync() => await DisposeAsync();
}

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}
