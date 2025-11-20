using HIT.BLL.Interfaces.ApprovalEngine;
using HIT.Common.DTOs.ApprovalEngine;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.ApplyLeave;
using HIT.DAL.Interfaces.ApprovalEngine;
using HIT.DAL.Models.ApprovalEngine;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ApprovalEngine
{
    public class ApprovalRuleService : IApprovalRuleService
    {
        private readonly IApprovalRuleRepository  _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        public ApprovalRuleService(IApprovalRuleRepository repository, IHttpContextAccessor httpContextAccessor,
         ITokenHelper tokenHelper)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }

        public async Task<ApprovalRuleResponse> CreateApprovalRuleAsync(ApprovalRuleRequest approvalRule)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var approvalRulemodel = new ApprovalRule
                {
                    RequestType = approvalRule.RequestType,
                    AllowCustomApprover = approvalRule.AllowCustomApprover,
                    CompanyId = companyId

                };
                var approvalId = await _repository.CreateApprovalRuleAsync(approvalRulemodel);

              return new ApprovalRuleResponse
                {
                    RuleId = approvalId,
                    RequestType = approvalRule.RequestType,
                    AllowCustomApprover = approvalRule.AllowCustomApprover,
                    CompanyId= companyId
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

                throw;
            }

        }

        public async Task<List<ApprovalRuleResponse>> GetAllAprovalRuleAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var approvalRules = await _repository.GetAllApprovalRulesAsync(companyId);
                return approvalRules.Select(ar => new ApprovalRuleResponse
                {
                    RuleId = ar.RuleId,
                    RequestType = ar.RequestType,
                    CompanyId = ar.CompanyId,
                    AllowCustomApprover = ar.AllowCustomApprover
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
