using System.Threading;
using System.Threading.Tasks;
using api_rest.Modules.Identity.Domain;

namespace api_rest.Modules.Identity.Application;

public interface IUserService
{
    Task<User?> FirstOrDefaultAsync(string login, string password, CancellationToken cancellationToken);
}
