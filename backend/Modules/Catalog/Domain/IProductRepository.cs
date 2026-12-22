using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace api_rest.Modules.Catalog.Domain;

public interface IProductRepository
{
    Task<IEnumerable<Product>> ListAsync(CancellationToken cancellationToken);
    Task<Product?> FindByIdAsync(int id, CancellationToken cancellationToken);
    Task<IEnumerable<Product>> FindByPlatformAsync(EUnitOfBook platform, CancellationToken cancellationToken);
}
