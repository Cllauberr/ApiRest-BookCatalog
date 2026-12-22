using System.Linq;
using api_rest.Domain.Repositories;
using api_rest.Domain.Models;
using api_rest.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using api_rest.Util;
using System.Threading;
using System.Threading.Tasks;

namespace api_rest.Persistence.Repositories;

public class UserRepository : BaseRepository, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<User?> FirstOrDefaultAsync(string login, string password, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(
            x => x.Login == login,
            cancellationToken);

        return user is not null && PasswordHasher.VerifyPassword(password, user.Password)
            ? user
            : null;
    }
}
