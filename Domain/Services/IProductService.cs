using api_rest.Domain.Models;
using api_rest.Domain.Helpers;

namespace api_rest.Domain.Services;

public interface IProductService
{
    Task<IEnumerable<Product>> ListAsync();
    Task<Product?> FindByIdAsync(int id);
    Task<IEnumerable<Product>> FindByPlatformAsync(EUnitOfBook platform);
}
