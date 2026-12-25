using PlayverseArena.Infrastructure.Context;

namespace PlayverseArena.Infrastructure.Repositories
{
    public class UserRepository(PlayverseArenaDbContext context)
    {
        private readonly PlayverseArenaDbContext _context = context;


    }
}
