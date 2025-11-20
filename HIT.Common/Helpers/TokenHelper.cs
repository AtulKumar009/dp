using DocumentFormat.OpenXml.Spreadsheet;
using HIT.Common.Interfaces;
using HIT.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HIT.Common.Helpers
{
    public class TokenHelper : ITokenHelper
    {
        private readonly IConfiguration _config;
        private readonly ILogger<TokenHelper> _logger;

        public TokenHelper(IConfiguration config, ILogger<TokenHelper> logger)
        {
            _config = config;
            _logger = logger;
        }

        public string GenerateJwt(User user)
        {
            try
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Email, user.EmailOrPhone),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("Latitude", user.Latitude.ToString()),
                    new Claim("Longitude", user.Longitude.ToString()),
                    new Claim("CompanyId", user.CompanyId?.ToString() ?? "null") // "null" until assigned
                };

                return GenerateToken(claims);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating JWT for user {UserId}", user.UserId);
                throw new Exception("Failed to generate JWT token.");
            }
        }

        public string GenerateEmployeeJwt(int employeeId, string name, string email, int companyId, double latitude, double longitude)
        {
            try
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, employeeId.ToString()),
                    new Claim(ClaimTypes.Name, name),
                    new Claim(ClaimTypes.Email, email),
                    new Claim(ClaimTypes.Role, "Employee"),
                    new Claim("CompanyId", companyId.ToString()),
                    new Claim("Latitude", latitude.ToString()),
                    new Claim("Longitude", longitude.ToString())
                };

                return GenerateToken(claims);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating JWT for employee {EmployeeId}", employeeId);
                throw new Exception("Failed to generate JWT token.");
            }
        }

        private string GenerateToken(IEnumerable<Claim> claims)
        {
            try
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddDays(7),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating JWT token");
                throw new Exception("Failed to create JWT token.");
            }
        }

        public int? GetCompanyIdFromToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(token);
                var companyIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "CompanyId");

                if (companyIdClaim != null && int.TryParse(companyIdClaim.Value, out int companyId))
                {
                    return companyId;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting CompanyId from token");
                return null;
            }
        }

        public int? GetCompanyIdFromHttpContext(HttpContext httpContext)
        {
            try
            {
                var companyIdClaim = httpContext.User?.FindFirst("CompanyId");
                if (companyIdClaim != null && int.TryParse(companyIdClaim.Value, out int companyId))
                {
                    return companyId;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error extracting CompanyId from HttpContext");
                return null;
            }
        }
    }
}
