using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace api_rest.Modules.Catalog.Domain;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> ListAsync(CancellationToken cancellationToken);
    Task AddAsync(Category category, CancellationToken cancellationToken);
    Task<Category?> FindByIdAsync(int id, CancellationToken cancellationToken);
    Task<IEnumerable<Category>> FindByNameAsync(string name, CancellationToken cancellationToken);
    void Update(Category category);
    void Remove(Category category);
}
