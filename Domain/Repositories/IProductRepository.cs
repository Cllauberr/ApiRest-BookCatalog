using api_rest.Domain.Models;
using api_rest.Domain.Helpers;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace api_rest.Domain.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> ListAsync(CancellationToken cancellationToken);
    Task<Product?> FindByIdAsync(int id, CancellationToken cancellationToken);
    Task<IEnumerable<Product>> FindByPlatformAsync(EUnitOfBook platform, CancellationToken cancellationToken);
}
