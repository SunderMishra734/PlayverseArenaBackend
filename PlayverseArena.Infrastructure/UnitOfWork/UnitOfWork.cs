using PlayverseArena.Application.Interfaces.Repositories;
using PlayverseArena.Application.Interfaces.UnitOfWork;
using PlayverseArena.Core.Utilities;
using PlayverseArena.Infrastructure.Context;
using PlayverseArena.Infrastructure.Repositories;

namespace PlayverseArena.Infrastructure.UnitOfWork
{
    public class UnitOfWork(PlayverseArenaDbContext context, AppSettings appSettings) : IUnitOfWork
    {
        private readonly PlayverseArenaDbContext _context = context;
        private readonly AppSettings _appSettings = appSettings;
        private IJWTHandlerRepository? _jwtHandlerRepository;
        private IAuthRepository? _authRepository;
        private IUserRepository? _userRepository;

        public IJWTHandlerRepository JWTHandlerRepository { get { return _jwtHandlerRepository ??= new JWTHandlerRepository(_appSettings); } }
        public IAuthRepository AuthRepository { get { return _authRepository ??= new AuthRepository(_context); } }
        public IUserRepository UserRepository { get { return _userRepository ??= new UserRepository(_context); } }
    }
}
