using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using api_rest.Modules.Catalog.Domain;

namespace api_rest.Modules.Catalog.Application;

public interface IProductService
{
    Task<IEnumerable<Product>> ListAsync(CancellationToken cancellationToken);
    Task<Product?> FindByIdAsync(int id, CancellationToken cancellationToken);
    Task<IEnumerable<Product>> FindByPlatformAsync(EUnitOfBook platform, CancellationToken cancellationToken);
}
