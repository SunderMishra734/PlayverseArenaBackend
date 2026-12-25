using PlayverseArena.Application.DTOs;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<Result<UserResponseDto>> CreateUser(CreateUserDto dto);
        Task<Result<UserResponseDto>> UpdateUser(int userId, UpdateUserDto dto);
        Task<Result<bool>> DeleteUser(int userId);
    }
}
