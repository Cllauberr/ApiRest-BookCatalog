using api_rest.Domain.Models;
using api_rest.Domain.Services;
using api_rest.Domain.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace api_rest.Services;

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
