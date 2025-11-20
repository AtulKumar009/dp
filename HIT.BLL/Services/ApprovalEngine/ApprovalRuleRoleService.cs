using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Models.ApprovalEngine;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApprovalEngine
{
    public class ApprovalRuleRoleService :IApprovalRuleRoleService
    {

        private readonly IApprovalRuleRoleRespository _approvalRuleRoleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public ApprovalRuleRoleService(IApprovalRuleRoleRespository approvalRuleRoleRespository, IHttpContextAccessor httpContextAccessor,
         ITokenHelper tokenHelper)
        {
            _approvalRuleRoleRepository = approvalRuleRoleRespository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<ApprovalRuleRoleResponse> CreateApprovalRuleRoleAsync(ApprovalRuleRoleRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
               var approvalRulemodel = new ApprovalRuleRole
                {
                   RuleId = request.RuleId,
                     RoleId = request.RoleId,
                        CompanyId = companyId,
                        SequenceOrder = request.SequenceOrder
 };
                 
                var approvalId = await _approvalRuleRoleRepository.CreateApprovalRuleRopeAync(approvalRulemodel);
                return new ApprovalRuleRoleResponse
                {
                    RuleRoleId=approvalId,
                    RuleId = request.RuleId,
                    RoleId = request.RoleId,
                    CompanyId = companyId,
                    SequenceOrder = request.SequenceOrder

                };
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                Console.WriteLine("[EXCEPTION]");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task<List<ApprovalRuleRoleResponse>> GetAllAprovalRuleAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var approvalRuleRoles = await _approvalRuleRoleRepository.GetAllApprovalRuleRolesAsync(companyId);
                return approvalRuleRoles.Select(role => new ApprovalRuleRoleResponse
                {
                    RuleRoleId = role.RuleRoleId,
                    RuleId = role.RuleId,
                    RoleId = role.RoleId,
                    CompanyId = role.CompanyId,
                    SequenceOrder = role.SequenceOrder
                }).ToList();
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                Console.WriteLine("[EXCEPTION]");
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }




        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }
    }
}
