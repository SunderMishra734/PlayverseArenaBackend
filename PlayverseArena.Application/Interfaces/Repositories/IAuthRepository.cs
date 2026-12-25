using PlayverseArena.Core.ModelEntities;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Interfaces.Repositories
{
    public interface IAuthRepository
    {
        Task<Result<bool>> ChangePassword(int userId, string email, string newPassword);
        Task<Result<UserToken>> CheckUser(string email, string password);
        Task UpdateLastLogin(int userId);
    }
}
