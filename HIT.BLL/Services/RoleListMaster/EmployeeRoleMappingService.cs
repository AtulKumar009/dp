using HIT.BLL.Interfaces.RoleListMaster;
using HIT.Common.DTOs.RoleListMaster;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.RoleListMaster;
using HIT.DAL.Models.RoleListMaster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.RoleListMaster
{
    public class EmployeeRoleMappingService :IEmployeeRoleMappingService
    {
        private readonly IEmployeeRoleMappingRepository _employeeRoleMappingRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        public EmployeeRoleMappingService(IEmployeeRoleMappingRepository employeeRoleMappingRepository , IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _employeeRoleMappingRepository = employeeRoleMappingRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }
        public async Task<EmployeeRoleMappingResposne> CreateEmployeeRoleMappingAsync(EmployeeRoleMappingRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.EmployeeName))
            {
                throw new ArgumentException("Employee Name is required.");
            }
            int companyId = GetCurrentCompanyId();
            var userName = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.Name ||
                c.Type == "name" || c.Type.EndsWith("/name"))?.Value;



            if (string.IsNullOrEmpty(userName))
                throw new UnauthorizedAccessException("User information not found in token.");
            var employeeRole = new EmployeeRoleMapping
            {
                RoleId = model.RoleId,
                RoleName = model.RoleName,
                EmployeeId = model.EmployeeId,
                EmployeeName = model.EmployeeName,
                AssignedAt = model.AssignedAt,
                AssignedBy = userName,
                CompanyId = companyId,


            };
            

            int EmployeeRoleMappingId = await _employeeRoleMappingRepository.CreateEmployeeRoleMappingAsync(employeeRole);


            return new EmployeeRoleMappingResposne
            {
                EmployeeRoleMappingId = EmployeeRoleMappingId,
                RoleId = model.RoleId,
                RoleName = model.RoleName,
                EmployeeId = model.EmployeeId,
                EmployeeName = model.EmployeeName,
                AssignedAt = model.AssignedAt,
                AssignedBy = userName
            };



        }
        public async Task<List<EmployeeRoleMappingResposne>> GetAllEmployeeRoleMappingsByEmployeeAsync()
        {
            int companyId = GetCurrentCompanyId();
            var EmployeeRoleMappings = await _employeeRoleMappingRepository.GetAllEmployeeRoleMappingsAsync( companyId);
            return EmployeeRoleMappings?.Select(MapToResponse).ToList();
        }

        private EmployeeRoleMappingResposne MapToResponse(EmployeeRoleMapping model)
        {
            return new EmployeeRoleMappingResposne
            {
                EmployeeRoleMappingId = model.EmployeeRoleMappingId,
                RoleId = model.RoleId,
                RoleName = model.RoleName,
                EmployeeId = model.EmployeeId,
                EmployeeName = model.EmployeeName,
                AssignedAt = model.AssignedAt,
                CompanyId=model.CompanyId,
                AssignedBy = model.AssignedBy
            };
        }
        public async Task<List<EmployeeRoleMappingResposne>> GetEmployeesByRoleAsync(int roleId, int companyId)
        {
            var employeeRoleMappings = await _employeeRoleMappingRepository.GetEmployeesByRoleAsync(roleId, companyId);
            return employeeRoleMappings.Select(MapToResponse).ToList();
        }
        public async Task<List<ApprovalRuleApproverResponse>> GetAllApproversAsync()
        {
            int compnayId = GetCurrentCompanyId();
            var mappings = await _employeeRoleMappingRepository.GetAllApprovalMappingsAsync(compnayId);

            var grouped = mappings
                .GroupBy(x => new { x.rule.RuleId, x.rule.RequestType })
                .Select(g => new ApprovalRuleApproverResponse
                {
                    RuleId = g.Key.RuleId,
                    RequestType = g.Key.RequestType,
                    Approvers = g.Select(m => new ApproverDto
                    {
                        EmployeeId = m.emp.EmployeeId,
                        EmployeeName = m.emp.EmployeeName,
                        RoleId = m.emp.RoleId,
                        RoleName = m.emp.RoleName,
                        SequenceOrder = m.ruleRole.SequenceOrder
                    }).ToList()
                })
                .ToList();

            return grouped;
        }
        public async Task<List<EmployeeRoleMappingResposne>> GetAllEmployeeRoleMappingsByEmployeeIdAsync(int employeeId)
        {
            int companyId = GetCurrentCompanyId(); // optional if you want to filter by company
            var employeeRoleMappings = await _employeeRoleMappingRepository.GetAllEmployeeRoleMappingsByEmployeeIdAsync(employeeId , companyId);

            // Optional: filter by companyId if needed
            var filtered = employeeRoleMappings.Where(x => x.CompanyId == companyId).ToList();

            return filtered.Select(MapToResponse).ToList();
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
    }
}
