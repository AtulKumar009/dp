using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using HIT.BLL.Interfaces;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;

namespace HIT.BLL.Services
{
    public class TokenManager : ITokenManager
    {
        private readonly IUserRepository _userRepo;

        public TokenManager(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<RefreshToken> GenerateAndSaveRefreshToken(int userId)
        {
            var rawToken = Guid.NewGuid().ToString();
            var hashedToken = BCrypt.Net.BCrypt.HashPassword(rawToken);

            var token = new RefreshToken
            {
                Token = hashedToken,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = userId
            };

            await _userRepo.SaveRefreshTokenAsync(token);
            return new RefreshToken { Token = rawToken };
        }
    }
}
