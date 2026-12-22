using api_rest.Modules.Catalog.Application;
using api_rest.Modules.Catalog.Domain;
using api_rest.Modules.Catalog.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace api_rest.Modules.Catalog;

public static class CatalogModule
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
