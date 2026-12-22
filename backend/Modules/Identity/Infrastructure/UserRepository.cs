using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using api_rest.Modules.Identity.Domain;
using api_rest.Persistence.Context;
using api_rest.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Identity.Infrastructure;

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
