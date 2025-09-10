using api_rest.Domain.Models;

namespace api_rest.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> FirstOrDefaultAsync(string login, string password);
}
