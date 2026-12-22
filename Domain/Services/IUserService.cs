using api_rest.Domain.Models;
using System.Threading;
using System.Threading.Tasks;

namespace api_rest.Domain.Services;

public interface IUserService
{
    Task<User?> FirstOrDefaultAsync(string login, string password, CancellationToken cancellationToken);
}
