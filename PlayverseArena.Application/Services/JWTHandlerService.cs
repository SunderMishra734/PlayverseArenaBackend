using PlayverseArena.Application.Interfaces.Services;
using PlayverseArena.Application.Interfaces.UnitOfWork;
using PlayverseArena.Core.ModelEntities;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Services
{
    public class JWTHandlerService(IUnitOfWork unitOfWork) : IJWTHandlerService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public Result<string> GenerateToken(UserToken ut)
        {
            if (ut.UserId > 0)
                return _unitOfWork.JWTHandlerRepository.GenerateToken(ut);
            else
                return Result<string>.Failure("Invalid user token");
        }
    }
}
