using Microsoft.IdentityModel.Tokens;
using PlayverseArena.Application.Interfaces.Repositories;
using PlayverseArena.Core.ModelEntities;
using PlayverseArena.Core.Utilities;
using System.Security.Claims;
using System.Text;

namespace PlayverseArena.Infrastructure.Repositories
{
    public class JWTHandlerRepository(AppSettings appSettings) : IJWTHandlerRepository
    {
        private readonly AppSettings _appSettings = appSettings;
        public Result<string> GenerateToken(UserToken ut)
        {
            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_appSettings.Jwt.Key);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, ut.UserId.ToString()),
                    new Claim(ClaimTypes.Role, ut.UserRole.ToString())
                ]),
                Expires = DateTime.Now.AddDays(_appSettings.Jwt.Expiration),
                Issuer = _appSettings.Jwt.Issuer,
                Audience = _appSettings.Jwt.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return Result<string>.Success(tokenHandler.WriteToken(token));
        }
    }
}
