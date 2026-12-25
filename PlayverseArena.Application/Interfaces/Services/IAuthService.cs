using PlayverseArena.Core.ModelEntities;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<Result<UserToken>> CheckUser(string email, string password);
    }
}
