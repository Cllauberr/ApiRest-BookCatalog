using api_rest.Modules.Catalog.Application;
using api_rest.Modules.Catalog;
using api_rest.Modules.Identity;
using api_rest.Modules.Identity.Application;
using api_rest.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Testalume.UnitTests;

public sealed class ModuleRegistrationTests
{
    [Fact]
    public void Catalog_module_registers_resolvable_services()
    {
        var services = CreateServices();
        services.AddCatalogModule();

        using var provider = services.BuildServiceProvider();

        Assert.IsType<CategoryService>(provider.GetRequiredService<ICategoryService>());
        Assert.IsType<ProductService>(provider.GetRequiredService<IProductService>());
    }

    [Fact]
    public void Identity_module_registers_resolvable_user_service()
    {
        var services = CreateServices();
        services.AddIdentityModule(CreateConfiguration(new string('k', 32)));

        using var provider = services.BuildServiceProvider();

        Assert.IsType<UserService>(provider.GetRequiredService<IUserService>());
    }

    [Fact]
    public void Identity_module_rejects_short_signing_keys()
    {
        var services = new ServiceCollection();

        var exception = Assert.Throws<InvalidOperationException>(
            () => services.AddIdentityModule(CreateConfiguration(new string('k', 31))));

        Assert.Equal("SecurityKey must contain at least 32 bytes.", exception.Message);
    }

    private static ServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql("Host=localhost;Database=unit-tests;Username=unit-tests;Password=not-used"));

        return services;
    }

    private static IConfiguration CreateConfiguration(string securityKey)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SecurityKey"] = securityKey,
                ["Issuer"] = "unit-tests",
                ["Audience"] = "unit-tests"
            })
            .Build();
    }
}
