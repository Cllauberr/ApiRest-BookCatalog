using api_rest.Domain.Models;
using System.Threading;
using System.Threading.Tasks;

namespace api_rest.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> FirstOrDefaultAsync(string login, string password, CancellationToken cancellationToken);
}
