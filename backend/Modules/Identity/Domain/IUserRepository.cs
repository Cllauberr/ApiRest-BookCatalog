using System.Threading;
using System.Threading.Tasks;

namespace api_rest.Modules.Identity.Domain;

public interface IUserRepository
{
    Task<User?> FirstOrDefaultAsync(string login, string password, CancellationToken cancellationToken);
}
