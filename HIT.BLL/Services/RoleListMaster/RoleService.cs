using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs.RoleListMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.RoleListMaster
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public RoleService(IRoleRepository roleRepository, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _roleRepository = roleRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<RoleListResponse> CreateRoleAsync(RoleListRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RoleName))
                throw new ArgumentException("Role name is required.");

            // Always get CompanyId from token
            int companyId = GetCurrentCompanyId();

            var userName = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c =>
                    c.Type == ClaimTypes.Name ||
                    c.Type == "name" ||
                    c.Type.EndsWith("/name")
                )?.Value;

            if (string.IsNullOrEmpty(userName))
                throw new UnauthorizedAccessException("User information not found in token.");

            var role = new RoleList
            {
                RoleName = request.RoleName,
                CompanyId = companyId,
                Description = request.Description,
                CreatedBy = userName
            };

            int roleId = await _roleRepository.CreateRoleAsync(role);

            return new RoleListResponse
            {
                RoleID = roleId,
                RoleName = role.RoleName,
                CompanyId = role.CompanyId,
                CreatedBy = role.CreatedBy,
                Description = role.Description
            };
        }

        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);


            // Debug logging for claims (remove or comment out in production)
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }


            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }


        public async Task<List<RoleListResponse>> GetAllRolesAsync()
        {
            int companyId = GetCurrentCompanyId();
            var roleList = await _roleRepository.GetAllRolesAsync(companyId);
            return roleList?.Select(MapToResponse).ToList();
        }

        private RoleListResponse MapToResponse(RoleList role)
        {
            return new RoleListResponse
            {
                RoleID = role.RoleID,
                RoleName = role.RoleName,
                CompanyId = role.CompanyId,
                CreatedBy = role.CreatedBy,
                Description = role.Description
            };
        }
    }
}
