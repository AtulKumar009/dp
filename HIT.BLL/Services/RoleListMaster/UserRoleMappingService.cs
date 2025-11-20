using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs.RoleListMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.RoleListMaster
{
    public class UserRoleMappingService : IUserRoleMappingService
    {
        private readonly IUserRoleMappingRepository _userRoleMappingRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public UserRoleMappingService(
            IUserRoleMappingRepository userRoleMappingRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper)
        {
            _userRoleMappingRepository = userRoleMappingRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<UserRoleMappingResponse> CreateUserRoleMappingAsync(UserRoleMappingRequest request)
        {
            try
            {
                // Input validation
                if (request == null)
                    throw new ArgumentNullException(nameof(request), "Request cannot be null.");

                if (request.UserId <= 0)
                    throw new ArgumentException("Invalid UserId. Must be greater than zero.", nameof(request.UserId));

                if (request.RoleId == null)
                    throw new ArgumentException("RoleId is required.", nameof(request.RoleId));

                // Get company ID from token
                int companyId = GetCurrentCompanyId();

                // Extract username from claims
                var userName = _httpContextAccessor.HttpContext?.User?
                    .Claims.FirstOrDefault(c =>
                        c.Type == ClaimTypes.Name ||
                        c.Type == "name" ||
                        c.Type.EndsWith("/name"))?.Value;

                if (string.IsNullOrEmpty(userName))
                    throw new UnauthorizedAccessException("User information not found in token.");

                // Create entity
                var userRole = new UserRoleMapping
                {
                    UserId = request.UserId,
                    UserName = request.UserName,
                    RoleId = request.RoleId,
                    RoleName = request.RoleName,
                    AssignedAt = DateTime.UtcNow,
                    AssignedBy = userName,
                    CompanyId = companyId,
                };

                // Log data before insert for debugging
                Console.WriteLine("[DEBUG] Creating UserRoleMapping:");
                Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(userRole));

                // Call repository
                int userRoleMappingId = await _userRoleMappingRepository.CreateUserRoleMappingAsync(userRole);

                return new UserRoleMappingResponse
                {
                    UserRoleMappingId = userRoleMappingId,
                    UserId = userRole.UserId,
                    UserName = userRole.UserName,
                    RoleId = userRole.RoleId,
                    RoleName = userRole.RoleName,
                    CompanyId = userRole.CompanyId,
                    AssignedAt = userRole.AssignedAt,
                    AssignedBy = userName
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] CreateUserRoleMappingAsync failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw; // Allow global middleware to handle HTTP 500 response
            }
        }

        public async Task<List<UserRoleMappingResponse>> GetAllUserRoleMappingsAsync()
        {
            try
            {
                var userRoleMappings = await _userRoleMappingRepository.GetAllUserRoleMappingsAsync();
                return userRoleMappings?.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] GetAllUserRoleMappingsAsync failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        private UserRoleMappingResponse MapToResponse(UserRoleMapping entity)
        {
            return new UserRoleMappingResponse
            {
                UserRoleMappingId = entity.UserRoleMappingId,
                UserId = entity.UserId,
                UserName = entity.UserName,
                RoleId = entity.RoleId,
                RoleName = entity.RoleName,
                CompanyId = entity.CompanyId,
                AssignedAt = entity.AssignedAt,
                AssignedBy = entity.AssignedBy
            };
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug log claims for troubleshooting
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing.");

            return companyId.Value;
        }
    }
}
