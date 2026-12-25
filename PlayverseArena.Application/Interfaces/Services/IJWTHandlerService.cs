using PlayverseArena.Core.ModelEntities;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Interfaces.Services
{
    public interface IJWTHandlerService
    {
        Result<string> GenerateToken(UserToken ut);
    }
}
