using PlayverseArena.Application.Interfaces.Services;
using PlayverseArena.Application.Interfaces.UnitOfWork;
using PlayverseArena.Application.Utilites;
using PlayverseArena.Core.ModelEntities;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Services
{
    public class AuthService(IUnitOfWork unitOfWork) : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<UserToken>> CheckUser(string email, string password)
        {
            password = PasswordHelper.HashPassword(password);
            var result = await _unitOfWork.AuthRepository.CheckUser(email, password);
            if (result.IsSuccess)
            {
                await _unitOfWork.AuthRepository.UpdateLastLogin(result.Value.UserId);
                return Result<UserToken>.Success(result.Value);
            }
            else
            {
                return Result<UserToken>.Failure();
            }
        }
    }
}
