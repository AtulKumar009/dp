using DocumentFormat.OpenXml.Drawing.Charts;
using HIT.BLL.Interfaces.ESI;
using HIT.Common.DTOs.ESI;
using HIT.Common.Enums.ESI;
using HIT.Common.Interfaces;
using HIT.DAL.db;
using HIT.DAL.Interfaces.ESI;
using HIT.DAL.Models.ESI;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.ESI
{
    public class ESIRuleService :IESIRuleService
    {
        private readonly IESIRuleRepository _ESIRuleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;



        public ESIRuleService(
            IESIRuleRepository eSIRuleRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor
            
            )
        {
            _ESIRuleRepository = eSIRuleRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }


        public async Task<List<ESIRuleResponse>> GetAllESIRulesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                var esiRules = await _ESIRuleRepository.GetAllESIRules(companyId);

                var response = esiRules.Select(e => new ESIRuleResponse
                {
                    RuleId = e.RuleId,
                    CompanyId = e.CompanyId,
                    EmployeeContributionRate = e.EmployeeContributionRate,
                    EmployerContributionRate = e.EmployerContributionRate,
                    WageCeiling = e.WageCeiling,
                    DisabledWageCeiling = e.DisabledWageCeiling,
                    DailyWageExemption = e.DailyWageExemption,
                    ESIApplicableComponents = string.IsNullOrEmpty(e.ESIApplicableComponents)
          ? new List<ESIComponent>()
          : e.ESIApplicableComponents.Split(",").Select(c => Enum.Parse<ESIComponent>(c.Trim())).ToList(),
                    EffectiveFrom = e.EffectiveFrom,
                    EffectiveTo = e.EffectiveTo,
                    IsActive = e.IsActive,
                    CreatedBy = e.CreatedBy,
                    CreatedAt = e.CreatedAt
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetAllESIRulesAsync failed: " + ex.Message);
                throw;
            }
        }
        public async Task<ESIRuleResponse?> GetESIRuleByIdAsync(int ruleId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Fetch the rule from repository
                var esiRule = await _ESIRuleRepository.GetESIRuleById(ruleId, companyId);

                if (esiRule == null)
                    return null;

                var response = new ESIRuleResponse
                {
                    RuleId = esiRule.RuleId,
                    CompanyId = esiRule.CompanyId,
                    EmployeeContributionRate = esiRule.EmployeeContributionRate,
                    EmployerContributionRate = esiRule.EmployerContributionRate,
                    WageCeiling = esiRule.WageCeiling,
                    DisabledWageCeiling = esiRule.DisabledWageCeiling,
                    DailyWageExemption = esiRule.DailyWageExemption,
                    ESIApplicableComponents = string.IsNullOrEmpty(esiRule.ESIApplicableComponents)
          ? new List<ESIComponent>()
          : esiRule.ESIApplicableComponents.Split(",").Select(c => Enum.Parse<ESIComponent>(c.Trim())).ToList(),
                    EffectiveFrom = esiRule.EffectiveFrom,
                    EffectiveTo = esiRule.EffectiveTo,
                    IsActive = esiRule.IsActive,
                    CreatedBy = esiRule.CreatedBy,
                    CreatedAt = esiRule.CreatedAt,
                };

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] GetESIRuleByIdAsync failed: " + ex.Message);
                throw;
            }
        }


        public async Task<ESIRuleResponse> CreateESIRuleAsync(ESIRuleRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                
                if (request.EmployeeContributionRate < 0 || request.EmployeeContributionRate > 100)
                    throw new ArgumentException("Employee contribution rate must be between 0 and 100.");

                if (request.EmployerContributionRate < 0 || request.EmployerContributionRate > 100)
                    throw new ArgumentException("Employer contribution rate must be between 0 and 100.");

                if (request.WageCeiling <= 0)
                    throw new ArgumentException("Wage ceiling must be greater than 0.");

                if (request.DisabledWageCeiling <= 0)
                    throw new ArgumentException("Disabled wage ceiling must be greater than 0.");

                if (request.DailyWageExemption < 0)
                    throw new ArgumentException("Daily wage exemption cannot be negative.");

                if (request.EffectiveTo.HasValue && request.EffectiveTo <= request.EffectiveFrom)
                    throw new ArgumentException("EffectiveTo must be later than EffectiveFrom.");

               
                var esiRule = new ESIRuleMaster
                {
                    CompanyId = companyId,
                    EmployeeContributionRate = request.EmployeeContributionRate,
                    EmployerContributionRate = request.EmployerContributionRate,
                    WageCeiling = request.WageCeiling,
                    ESIApplicableComponents = request.ESIApplicableComponents.ToString(),
                    DisabledWageCeiling = request.DisabledWageCeiling,
                    DailyWageExemption = request.DailyWageExemption,
                    EffectiveFrom = request.EffectiveFrom,
                    EffectiveTo = request.EffectiveTo,
                    IsActive = request.IsActive,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                
                int newRuleId = await _ESIRuleRepository.CreateESIRuleAsync(esiRule);

             
                var response = new ESIRuleResponse
                {
                    RuleId = newRuleId,
                    CompanyId = esiRule.CompanyId,
                    EmployeeContributionRate = esiRule.EmployeeContributionRate,
                    EmployerContributionRate = esiRule.EmployerContributionRate,
                    WageCeiling = esiRule.WageCeiling,
                    DisabledWageCeiling = esiRule.DisabledWageCeiling,
                    DailyWageExemption = esiRule.DailyWageExemption,
                    ESIApplicableComponents = esiRule.ESIApplicableComponents.Split(", ").Select(c => Enum.Parse<ESIComponent>(c)).ToList(),
                    EffectiveFrom = esiRule.EffectiveFrom,
                    EffectiveTo = esiRule.EffectiveTo,
                    IsActive = esiRule.IsActive,
                    CreatedBy = esiRule.CreatedBy,
                    CreatedAt = esiRule.CreatedAt
                };

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] CreateESIRuleAsync failed: " + ex.Message);
                throw;
            }
        }



        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);
            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User ID not found in token or invalid.");

            return userId;
        }














    }
}
