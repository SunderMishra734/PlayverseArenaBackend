using PlayverseArena.Application.Interfaces.Repositories;

namespace PlayverseArena.Application.Interfaces.UnitOfWork
{
    public interface IUnitOfWork
    {
        IJWTHandlerRepository JWTHandlerRepository { get; }
        IAuthRepository AuthRepository { get; }
        IUserRepository UserRepository { get; }
    }
}
