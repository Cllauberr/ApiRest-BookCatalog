using api_rest.Modules.Catalog.Domain;
using api_rest.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Testalume.IntegrationTests;

public sealed class PostgreSqlPersistenceTests
{
    [Fact]
    public async Task Initial_migration_creates_schema_and_persists_a_category()
    {
        var connectionString = GetTestConnectionString();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var context = new AppDbContext(options);
        await context.Database.MigrateAsync();

        var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
        Assert.Contains("20261217163721_InitialPostgreSqlSchema", appliedMigrations);

        var tableNames = await GetPublicTableNamesAsync(context);
        Assert.Contains("Authors", tableNames);
        Assert.Contains("Categories", tableNames);
        Assert.Contains("Products", tableNames);
        Assert.Contains("Users", tableNames);

        await using var transaction = await context.Database.BeginTransactionAsync();
        var category = new Category { Name = "integration-test" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var persistedCategory = await context.Categories
            .AsNoTracking()
            .SingleAsync(item => item.Id == category.Id);

        Assert.Equal(category.Name, persistedCategory.Name);
        await transaction.RollbackAsync();
    }

    private static string GetTestConnectionString()
    {
        var connectionString = Environment.GetEnvironmentVariable(
            "TESTALUME_TEST_DATABASE_CONNECTIONSTRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set TESTALUME_TEST_DATABASE_CONNECTIONSTRING to an isolated PostgreSQL test database.");
        }

        var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString);
        if (connectionStringBuilder.Database != "testalume_integration_tests")
        {
            throw new InvalidOperationException(
                "Integration tests may only use the testalume_integration_tests database.");
        }

        return connectionString;
    }

    private static async Task<List<string>> GetPublicTableNamesAsync(AppDbContext context)
    {
        var tableNames = new List<string>();
        await context.Database.OpenConnectionAsync();

        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.CommandText = """
            SELECT table_name
            FROM information_schema.tables
            WHERE table_schema = 'public';
            """;

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tableNames.Add(reader.GetString(0));
        }

        return tableNames;
    }
}
