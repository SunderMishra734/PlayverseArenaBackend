using PlayverseArena.Core.ModelEntities;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Interfaces.Repositories
{
    public interface IJWTHandlerRepository
    {
        Result<string> GenerateToken(UserToken ut);
    }
}
