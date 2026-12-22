using api_rest.Modules.Catalog.Domain;

namespace api_rest.Modules.Catalog.Api;

public static class CatalogMapper
{
    public static CategoryResource ToResource(Category category)
    {
        return new CategoryResource
        {
            Id = category.Id,
            Name = category.Name
        };
    }

    public static ProductResource ToResource(Product product)
    {
        return new ProductResource
        {
            Id = product.Id,
            Name = product.Name,
            QuantityInPackage = product.QuantityInPackage,
            UnitOfBook = product.UnitOfBook.ToDescriptionString(),
            Category = ToResource(product.Category)
        };
    }

    public static Category ToModel(SaveCategoryResource resource)
    {
        return new Category
        {
            Name = resource.Name
        };
    }

}
