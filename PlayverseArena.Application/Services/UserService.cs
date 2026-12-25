using PlayverseArena.Application.DTOs;
using PlayverseArena.Application.Interfaces.Services;
using PlayverseArena.Application.Interfaces.UnitOfWork;
using PlayverseArena.Application.Utilites;
using PlayverseArena.Core.Utilities;

namespace PlayverseArena.Application.Services
{
    public class UserService(IUnitOfWork unitOfWork) : IUserService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Result<UserResponseDto>> CreateUser(CreateUserDto dto)
        {
            var passwordHash = PasswordHelper.HashPassword(dto.Password);
            return await _unitOfWork.UserRepository.CreateUser(dto, passwordHash);
        }

        public async Task<Result<UserResponseDto>> UpdateUser(int userId, UpdateUserDto dto)
        {
            if (userId <= 0)
                return Result<UserResponseDto>.Failure("Invalid user ID.");

            return await _unitOfWork.UserRepository.UpdateUser(userId, dto);
        }

        public async Task<Result<bool>> DeleteUser(int userId)
        {
            if (userId <= 0)
                return Result<bool>.Failure("Invalid user ID.");

            return await _unitOfWork.UserRepository.DeleteUser(userId);
        }
    }
}
