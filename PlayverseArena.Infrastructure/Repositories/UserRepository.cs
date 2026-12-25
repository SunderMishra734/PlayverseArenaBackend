using Microsoft.EntityFrameworkCore;
using PlayverseArena.Application.DTOs;
using PlayverseArena.Application.Interfaces.Repositories;
using PlayverseArena.Core.Enums;
using PlayverseArena.Core.Utilities;
using PlayverseArena.Infrastructure.Context;

namespace PlayverseArena.Infrastructure.Repositories
{
    public class UserRepository(PlayverseArenaDbContext context) : IUserRepository
    {
        private readonly PlayverseArenaDbContext _context = context;

        public async Task<Result<UserResponseDto>> CreateUser(CreateUserDto dto, string passwordHash)
        {
            var normalizedEmail = dto.Email.Trim();
            var emailExists = await _context.Users.AnyAsync(u => u.Email == normalizedEmail);
            if (emailExists)
            {
                return Result<UserResponseDto>.Failure("A user with this email already exists.");
            }

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = normalizedEmail,
                PhoneNumber = dto.PhoneNumber.Trim(),
                PasswordHash = passwordHash,
                Role = (byte)dto.Role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Result<UserResponseDto>.Success(MapToResponseDto(user), "User created successfully.");
        }

        public async Task<Result<UserResponseDto>> UpdateUser(int userId, UpdateUserDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
            {
                return Result<UserResponseDto>.Failure("User not found.");
            }

            var normalizedEmail = dto.Email.Trim();
            var emailExists = await _context.Users.AnyAsync(u => u.Email == normalizedEmail && u.UserId != userId);
            if (emailExists)
            {
                return Result<UserResponseDto>.Failure("A user with this email already exists.");
            }

            user.FullName = dto.FullName.Trim();
            user.Email = normalizedEmail;
            user.PhoneNumber = dto.PhoneNumber.Trim();
            user.Role = (byte)dto.Role;
            if (dto.IsActive.HasValue)
            {
                user.IsActive = dto.IsActive.Value;
            }
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Result<UserResponseDto>.Success(MapToResponseDto(user), "User updated successfully.");
        }

        public async Task<Result<bool>> DeleteUser(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive);
            if (user == null)
            {
                return Result<bool>.Failure("User not found.");
            }

            user.IsActive = false;
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Result<bool>.Success(true, "User deleted successfully.");
        }

        private static UserResponseDto MapToResponseDto(User user)
        {
            return new UserResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = (PlayverseArenaEnum.UserRole)user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                LastLogin = user.LastLogin
            };
        }
    }
}
