using PlayverseArena.Application.DTOs;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<Result<UserResponseDto>> CreateUser(CreateUserDto dto, string passwordHash);
        Task<Result<UserResponseDto>> UpdateUser(int userId, UpdateUserDto dto);
        Task<Result<bool>> DeleteUser(int userId);
    }
}
