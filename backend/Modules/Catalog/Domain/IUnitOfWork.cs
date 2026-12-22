using System.Threading;
using System.Threading.Tasks;

namespace api_rest.Modules.Catalog.Domain
{
   public interface IUnitOfWork
    {
        Task CompleteAsync(CancellationToken cancellationToken);
    }
}
