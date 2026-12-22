using api_rest.Domain.Helpers;
using api_rest.Domain.Models;
using api_rest.Extensions;
using api_rest.Resources;

namespace api_rest.Mapping;

public static class ApiMapper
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

    public static User ToModel(AuthUserResource resource)
    {
        return new User
        {
            Login = resource.Login,
            Password = resource.Password
        };
    }

}
