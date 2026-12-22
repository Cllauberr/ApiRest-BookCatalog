namespace api_rest.Modules.Library;

public static class LibraryModule
{
    public static IServiceCollection AddLibraryModule(this IServiceCollection services)
    {
        services.AddScoped<CategoryService>();
        services.AddScoped<AuthoringService>();
        services.AddScoped<ReviewService>();
        services.AddScoped<AppealService>();
        services.AddScoped<AvailabilityService>();
        services.AddScoped<PublicCatalogService>();
        return services;
    }
}
