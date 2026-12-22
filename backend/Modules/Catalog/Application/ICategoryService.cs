using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using api_rest.Modules.Catalog.Domain;

namespace api_rest.Modules.Catalog.Application;

public interface ICategoryService
{
    Task<IEnumerable<Category>> ListAsync(CancellationToken cancellationToken);
    Task<CategoryResponse> SaveAsync(Category category, CancellationToken cancellationToken);
    Task<Category?> FindByIdAsync(int id, CancellationToken cancellationToken);
    Task<IEnumerable<Category>> FindByNameAsync(string name, CancellationToken cancellationToken);
    Task<CategoryResponse> UpdateAsync(int id, Category category, CancellationToken cancellationToken);
    Task<CategoryResponse> DeleteAsync(int id, CancellationToken cancellationToken);
}
