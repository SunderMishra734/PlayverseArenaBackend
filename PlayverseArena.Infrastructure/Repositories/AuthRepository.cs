using Microsoft.EntityFrameworkCore;
using PlayverseArena.Application.Interfaces.Repositories;
using PlayverseArena.Core.Enums;
using PlayverseArena.Core.ModelEntities;
using PlayverseArena.Core.Utilities;
using PlayverseArena.Infrastructure.Context;

namespace PlayverseArena.Infrastructure.Repositories
{
    public class AuthRepository(PlayverseArenaDbContext context) : IAuthRepository
    {
        private readonly PlayverseArenaDbContext _context = context;

        public async Task<Result<UserToken>> CheckUser(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == password);
            if (user == null)
            {
                return Result<UserToken>.Failure("Invalid email or password.");
            }
            var token = new UserToken
            {
                UserId = user.UserId,
                UserRole = (PlayverseArenaEnum.UserRole)user.Role
            };
            return Result<UserToken>.Success(token);
        }

        public async Task<Result<bool>> ChangePassword(int userId, string email, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.Email == email && u.IsActive);
            if (user == null)
            {
                return Result<bool>.Failure("User not found.");
            }
            user.PasswordHash = newPassword;
            await _context.SaveChangesAsync();
            return Result<bool>.Success(true, "Password changed successfully.");
        }

        public async Task UpdateLastLogin(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user != null)
            {
                user.LastLogin = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }
    }
}
