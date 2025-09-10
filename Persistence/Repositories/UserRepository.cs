using System.Linq;
using api_rest.Domain.Repositories;
using api_rest.Domain.Models;
using api_rest.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Persistence.Repositories;

public class UserRepository : BaseRepository, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<User?> FirstOrDefaultAsync(string login, string password)
    {
        return await _context.Users.FirstOrDefaultAsync(x => x.Login == login && x.Password == password);
    }
}
