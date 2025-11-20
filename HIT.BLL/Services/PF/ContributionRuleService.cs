using HIT.BLL.Interfaces.PF;
using HIT.Common.DTOs.PF.ContributionRule;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.PF;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.PF
{
    public class ContributionRuleService : IContributionRuleService
    {
        private readonly IContributionRuleRepository _contributionRuleRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public ContributionRuleService(
            IContributionRuleRepository contributionRuleRepository,
            ITokenHelper tokenHelper,
            IHttpContextAccessor httpContextAccessor
        )
        {
            _contributionRuleRepository = contributionRuleRepository;
            _tokenHelper = tokenHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<ContributionRuleResponse>> GetAllContributionRulesAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Fetch all active rules for the current company
                var rules = await _contributionRuleRepository.GetAllContributionRulesAsync(companyId);

                // Map DAL model to DTO
                var response = rules.Select(r => new ContributionRuleResponse
                {
                    ContributionRuleId = r.ContributionRuleId,
                    ComponentName = r.ComponentName,
                    Code = r.Code,
                    AccountType = r.AccountType,
                    Percentage = r.Percentage,
                    IsEmployerShare = r.IsEmployerShare,
                    CalculationType = r.CalculationType,
                    DependsOnRuleId = r.DependsOnRuleId,
                    HasCeiling = r.HasCeiling,
                    CeilingAmount = r.CeilingAmount,
                    MaxContribution = r.MaxContribution,
                    EffectiveFrom = r.EffectiveFrom,
                    EffectiveTo = r.EffectiveTo,
                    IsActive = r.IsActive
                }).ToList();

                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ContributionRuleService.GetAllContributionRulesAsync failed: " + ex.Message);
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


        public async Task<ContributionRuleResponse?> GetContributionRuleByIdAsync(int contributionRuleId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();

                // Fetch the rule from repository
                var rule = await _contributionRuleRepository.GetContributionRuleById(contributionRuleId, companyId);

                if (rule == null)
                    return null; // matches the nullable return type

                // Map DAL model to DTO
                return new ContributionRuleResponse
                {
                    ContributionRuleId = rule.ContributionRuleId,
                    ComponentName = rule.ComponentName,
                    Code = rule.Code,
                    AccountType = rule.AccountType,
                    Percentage = rule.Percentage,
                    IsEmployerShare = rule.IsEmployerShare,
                    CalculationType = rule.CalculationType,
                    DependsOnRuleId = rule.DependsOnRuleId,
                    HasCeiling = rule.HasCeiling,
                    CeilingAmount = rule.CeilingAmount,
                    MaxContribution = rule.MaxContribution,
                    EffectiveFrom = rule.EffectiveFrom,
                    EffectiveTo = rule.EffectiveTo,
                    IsActive = rule.IsActive,
                    CreatedAt = rule.CreatedAt,
                    CreatedBy = rule.CreatedBy
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ContributionRuleService.GetContributionRuleByIdAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<ContributionRuleResponse> CreateContributionRuleAsync(ContributionRuleRequest request)
        {
            try
            {
                // --- 1. Validate request ---
                if (request == null)
                    throw new ArgumentNullException(nameof(request), "Contribution rule request cannot be null.");

                if (string.IsNullOrWhiteSpace(request.ComponentName))
                    throw new ArgumentException("ComponentName is required.", nameof(request.ComponentName));

                if (string.IsNullOrWhiteSpace(request.Code))
                    throw new ArgumentException("Code is required.", nameof(request.Code));

                if (string.IsNullOrWhiteSpace(request.AccountType))
                    throw new ArgumentException("AccountType is required.", nameof(request.AccountType));

                if (request.Percentage < 0)
                    throw new ArgumentException("Percentage cannot be negative.", nameof(request.Percentage));

                if (request.HasCeiling && (!request.CeilingAmount.HasValue || request.CeilingAmount.Value <= 0))
                    throw new ArgumentException("CeilingAmount must be set and greater than 0 when HasCeiling is true.", nameof(request.CeilingAmount));

                if (request.EffectiveFrom == default)
                    throw new ArgumentException("EffectiveFrom is required.", nameof(request.EffectiveFrom));

                if (request.EffectiveTo.HasValue && request.EffectiveTo <= request.EffectiveFrom)
                    throw new ArgumentException("EffectiveTo must be after EffectiveFrom.", nameof(request.EffectiveTo));

                // --- 2. Context values ---
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();
                DateTime now = DateTime.UtcNow;

                // --- 3. Map DTO to DAL model ---
                var contributionRule = new HIT.DAL.Models.PF.ContributionRule
                {
                    ComponentName = request.ComponentName.Trim(),
                    Code = request.Code.Trim(),
                    AccountType = request.AccountType.Trim(),
                    Percentage = request.Percentage,
                    IsEmployerShare = request.IsEmployerShare,
                    CalculationType = string.IsNullOrWhiteSpace(request.CalculationType) ? "Percentage" : request.CalculationType.Trim(),
                    DependsOnRuleId = request.DependsOnRuleId,
                    HasCeiling = request.HasCeiling,
                    CeilingAmount = request.CeilingAmount,
                    MaxContribution = request.MaxContribution,
                    CompanyId = companyId,
                    EffectiveFrom = request.EffectiveFrom,
                    EffectiveTo = request.EffectiveTo,
                    IsActive = request.IsActive,
                    CreatedAt = now,
                    CreatedBy = userId
                };

                // --- 4. Insert into DB ---
                int insertedId = await _contributionRuleRepository.CreateContributionRules(contributionRule);

                // --- 5. Fetch inserted record ---
                var insertedRule = await _contributionRuleRepository.GetContributionRuleById(insertedId, companyId);
                if (insertedRule == null)
                    throw new Exception("Contribution rule was created but could not be retrieved.");

                // --- 6. Map to response DTO ---
                return new ContributionRuleResponse
                {
                    ContributionRuleId = insertedRule.ContributionRuleId,
                    ComponentName = insertedRule.ComponentName,
                    Code = insertedRule.Code,
                    AccountType = insertedRule.AccountType,
                    Percentage = insertedRule.Percentage,
                    IsEmployerShare = insertedRule.IsEmployerShare,
                    CalculationType = insertedRule.CalculationType,
                    DependsOnRuleId = insertedRule.DependsOnRuleId,
                    HasCeiling = insertedRule.HasCeiling,
                    CeilingAmount = insertedRule.CeilingAmount,
                    MaxContribution = insertedRule.MaxContribution,
                    EffectiveFrom = insertedRule.EffectiveFrom,
                    EffectiveTo = insertedRule.EffectiveTo,
                    IsActive = insertedRule.IsActive,
                    CreatedAt = insertedRule.CreatedAt,
                    CreatedBy = insertedRule.CreatedBy
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ContributionRuleService.CreateContributionRuleAsync failed: " + ex.Message);
                throw;
            }
        }

        public async Task<ContributionRuleUpdateResponse> UpdateContributionRuleAsync(int contributionRuleId, ContributionRuleUpdateRequest request)
        {
            try
            {
                if (request == null) throw new ArgumentNullException(nameof(request));
                if (contributionRuleId <= 0) throw new ArgumentException("Invalid ContributionRuleId");

                int userId = GetCurrentUserId();
                int companyId = GetCurrentCompanyId();
                DateTime now = DateTime.UtcNow;

                // --- 1. Fetch existing record ---
                var existing = await _contributionRuleRepository.GetContributionRuleById(contributionRuleId, companyId);
                if (existing == null) throw new Exception("Contribution rule not found");

                // --- 2. Merge only non-null fields ---
                existing.ComponentName = request.ComponentName ?? existing.ComponentName;
                existing.Code = request.Code ?? existing.Code;
                existing.AccountType = request.AccountType ?? existing.AccountType;
                existing.Percentage = request.Percentage ?? existing.Percentage;
                existing.IsEmployerShare = request.IsEmployerShare ?? existing.IsEmployerShare;
                existing.CalculationType = request.CalculationType ?? existing.CalculationType;

                // --- 2a. Safe update for DependsOnRuleId (avoid FK conflict) ---
                if (request.DependsOnRuleId.HasValue)
                {
                    if (request.DependsOnRuleId.Value == 0)
                    {
                        existing.DependsOnRuleId = null; // remove dependency
                    }
                    else
                    {
                        if (request.DependsOnRuleId.Value == contributionRuleId)
                            throw new ArgumentException("A rule cannot depend on itself");

                        var dependsOnRule = await _contributionRuleRepository.GetContributionRuleById(request.DependsOnRuleId.Value, companyId);
                        if (dependsOnRule == null)
                            throw new ArgumentException("DependsOnRuleId does not exist");

                        existing.DependsOnRuleId = request.DependsOnRuleId;
                    }
                }

                existing.HasCeiling = request.HasCeiling ?? existing.HasCeiling;
                existing.CeilingAmount = request.CeilingAmount ?? existing.CeilingAmount;
                existing.MaxContribution = request.MaxContribution ?? existing.MaxContribution;
                existing.EffectiveFrom = request.EffectiveFrom ?? existing.EffectiveFrom;
                existing.EffectiveTo = request.EffectiveTo ?? existing.EffectiveTo;
                existing.IsActive = request.IsActive ?? existing.IsActive;

                existing.UpdatedAt = now;
                existing.UpdatedBy = userId;

                // --- 3. Call repository to save ---
                bool success = await _contributionRuleRepository.UpdateContributionRuleAsync(existing);
                if (!success) throw new Exception("Update failed");

                // --- 4. Map to response DTO ---
                return new ContributionRuleUpdateResponse
                {
                    ContributionRuleId = existing.ContributionRuleId,
                    ComponentName = existing.ComponentName,
                    Code = existing.Code,
                    AccountType = existing.AccountType,
                    Percentage = existing.Percentage,
                    IsEmployerShare = existing.IsEmployerShare,
                    CalculationType = existing.CalculationType,
                    DependsOnRuleId = existing.DependsOnRuleId,
                    HasCeiling = existing.HasCeiling,
                    CeilingAmount = existing.CeilingAmount,
                    MaxContribution = existing.MaxContribution,
                    EffectiveFrom = existing.EffectiveFrom,
                    EffectiveTo = existing.EffectiveTo,
                    IsActive = existing.IsActive,
                    UpdatedAt = existing.UpdatedAt ?? now,
                    UpdatedBy = existing.UpdatedBy
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERROR] ContributionRuleService.UpdateContributionRuleAsync failed: " + ex.Message);
                throw;
            }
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
