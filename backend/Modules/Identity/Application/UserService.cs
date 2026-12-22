using System.Threading;
using System.Threading.Tasks;
using api_rest.Modules.Identity.Domain;

namespace api_rest.Modules.Identity.Application;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> FirstOrDefaultAsync(string login, string password, CancellationToken cancellationToken)
    {
        return await _userRepository.FirstOrDefaultAsync(login, password, cancellationToken);
    }
}
