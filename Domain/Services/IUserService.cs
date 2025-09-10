using api_rest.Domain.Models;

namespace api_rest.Domain.Services;

public interface IUserService
{
    Task<User?> FirstOrDefaultAsync(string login, string password);
}
