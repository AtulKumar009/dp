using HIT.BLL.Interfaces.SalaryStruct;
using HIT.Common.DTOs.SalaryStruct;
using HIT.DAL.Interfaces.SalaryStruct;
using HIT.DAL.Models.SalaryStruct;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.SalaryStruct
{
    public class DynamicSalaryRuleService : IDynamicSalaryRuleService
    {
        private readonly IDynamicSalaryRuleRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<DynamicSalaryRuleService> _logger;

        public DynamicSalaryRuleService(
            IDynamicSalaryRuleRepository repository,
            IHttpContextAccessor httpContextAccessor,
            ILogger<DynamicSalaryRuleService> logger)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        // =====================================================
        // Helpers
        // =====================================================
        private int GetCurrentUserId()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                throw new UnauthorizedAccessException("User authentication failed.");

            return userId;
        }

        private int GetCurrentCompanyId()
        {
            var companyIdClaim = _httpContextAccessor.HttpContext?.User?
                .Claims.FirstOrDefault(c => c.Type == "CompanyId")?.Value;

            if (string.IsNullOrEmpty(companyIdClaim) || !int.TryParse(companyIdClaim, out int companyId))
                throw new UnauthorizedAccessException("Company ID missing from request.");

            return companyId;
        }

        // =====================================================
        // Service Methods
        // =====================================================

        public async Task<DynamicComponentSalaryRuleResponse> CreateFullRuleAsync(
      DynamicComponentSalaryRuleRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                int userId = GetCurrentUserId();

                // 🔒 Block duplicate rule creation
                var existingRule = await _repository.GetAllAsync(companyId);

                if (existingRule != null && existingRule.Any())
                {
                    throw new ArgumentException(
                        "Dynamic salary rule already exists for this company. Please update the existing rule.");
                }

                var rule = new DynamicComponentSalaryRule
                {
                    CompanyId = companyId,
                    ProrateByAttendance = request.ProrateByAttendance,
                    NetSalaryRoundingPolicy = request.NetSalaryRoundingPolicy,
                    RoundingNearestValue = request.RoundingNearestValue,
                    AllowNegativeSalary = request.AllowNegativeSalary,
                    FullMonthDays = request.FullMonthDays,
                    MinHoursForFullDay = request.MinHoursForFullDay,
                    MinHoursForHalfDay = request.MinHoursForHalfDay,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId,

                    Components = request.Components?.Select(c => new SalaryComponentConfig
                    {
                        ComponentName = c.ComponentName,
                        IsAttendanceSensitive = c.IsAttendanceSensitive,
                        CalculationFormula = c.CalculationFormula,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userId
                    }).ToList()
                };

                int ruleId = await
_repository.CreateFullRuleAsync(
rule);

                var createdRule = await _repository.GetByIdAsync(ruleId, companyId);

                return MapToResponse(createdRule!);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error while creating DynamicComponentSalaryRule");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating DynamicComponentSalaryRule");
                throw new Exception(
                    "Could not create dynamic salary rule. Please try again later.");
            }
        }

        public async Task<DynamicComponentSalaryRuleResponse> UpdateFullRuleAsync(int ruleId, DynamicComponentSalaryRuleRequest request)
        {
            try
            {
                var rule = await _repository.GetByIdAsync(ruleId, GetCurrentCompanyId());

                if (rule == null)
                    throw new Exception($"Rule with ID {ruleId} not found.");

                // Update properties
                rule.ProrateByAttendance = request.ProrateByAttendance;
                rule.NetSalaryRoundingPolicy = request.NetSalaryRoundingPolicy;
                rule.RoundingNearestValue = request.RoundingNearestValue;
                rule.AllowNegativeSalary = request.AllowNegativeSalary;
                rule.FullMonthDays = request.FullMonthDays;
                rule.MinHoursForFullDay = request.MinHoursForFullDay;
                rule.MinHoursForHalfDay = request.MinHoursForHalfDay;
                rule.UpdatedAt = DateTime.Now;
                rule.UpdatedBy = GetCurrentUserId();

                var components = request.Components?.Select(c => new SalaryComponentConfig
                {
                    ComponentName = c.ComponentName,
                    IsAttendanceSensitive = c.IsAttendanceSensitive,
                    CalculationFormula = c.CalculationFormula,
                    CreatedAt = DateTime.Now,
                    CreatedBy = GetCurrentUserId()
                }).ToList();

                bool updated = await _repository.UpdateFullRuleAsync(rule, components!);

                if (!updated)
                    throw new Exception($"Failed to update rule with ID {ruleId}");

                var updatedRule = await _repository.GetByIdAsync(ruleId, rule.CompanyId!.Value);

                return MapToResponse(updatedRule!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating DynamicComponentSalaryRule ID {RuleId}", ruleId);
                throw;
            }
        }

        public async Task<List<DynamicComponentSalaryRuleResponse>> GetAllAsync()
        {
            int companyId = GetCurrentCompanyId();

            try
            {
                var rules = await _repository.GetAllAsync(companyId);

                if (rules == null || !rules.Any())
                {
                    // Instead of throwing, return an empty list
                    _logger.LogInformation("No Dynamic Salary Rules found for companyId={CompanyId}", companyId);
                    return new List<DynamicComponentSalaryRuleResponse>();
                }

                return rules.Select(MapToResponse).ToList();
            }
            catch (InvalidOperationException ex)
            {
                // Known user-friendly errors
                _logger.LogWarning(ex, "User-friendly exception while fetching rules for companyId={CompanyId}", companyId);
                throw new InvalidOperationException(ex.Message); // pass exact message to controller
            }
            catch (Exception ex)
            {
                // Unexpected errors
                _logger.LogError(ex, "Unexpected error fetching DynamicComponentSalaryRules for companyId={CompanyId}", companyId);
                throw new Exception("An unexpected error occurred while fetching Dynamic Salary Rules.");
            }
        }

        public async Task<DynamicComponentSalaryRuleResponse?> GetByIdAsync(int ruleId)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                var rule = await _repository.GetByIdAsync(ruleId, companyId);

                return rule == null ? null : MapToResponse(rule);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching DynamicComponentSalaryRule ID {RuleId}", ruleId);
                throw;
            }
        }

        // =====================================================
        // Mapping
        // =====================================================
        private DynamicComponentSalaryRuleResponse MapToResponse(DynamicComponentSalaryRule rule)
        {
            if (rule == null)
                throw new ArgumentNullException(nameof(rule));

            return new DynamicComponentSalaryRuleResponse
            {
                Id = rule.Id!.Value,
                CompanyId = rule.CompanyId!.Value,
                ProrateByAttendance = rule.ProrateByAttendance ?? false,
                NetSalaryRoundingPolicy = rule.NetSalaryRoundingPolicy,
                RoundingNearestValue = rule.RoundingNearestValue,
                AllowNegativeSalary = rule.AllowNegativeSalary ?? false,
                FullMonthDays = rule.FullMonthDays ?? 0,
                MinHoursForFullDay = rule.MinHoursForFullDay ?? 0,
                MinHoursForHalfDay = rule.MinHoursForHalfDay ?? 0,
                CreatedAt = rule.CreatedAt ?? DateTime.Now,
                CreatedBy = rule.CreatedBy ?? 0,
                UpdatedAt = rule.UpdatedAt,
                UpdatedBy = rule.UpdatedBy,
                Components = rule.Components?.Select(c => new SalaryComponentConfigResponse
                {
                    Id = c.RuleId!.Value,
                    RuleId = c.RuleId!.Value,
                    ComponentName = c.ComponentName,
                    IsAttendanceSensitive = c.IsAttendanceSensitive ?? false,
                    CalculationFormula = c.CalculationFormula,
                    CreatedAt = c.CreatedAt,
                    CreatedBy = c.CreatedBy ?? 0,
                    UpdatedAt = c.UpdatedAt,
                    UpdatedBy = c.UpdatedBy
                }).ToList()
            };
        }
    }
}