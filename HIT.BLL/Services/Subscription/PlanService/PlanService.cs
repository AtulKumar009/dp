using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.Subscription.ModuleInterface;
using HIT.BLL.Interfaces.Subscription.PlanModelInterface;
using HIT.Common.DTOs.Subscription.PlanModel;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models.Subscription;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Subscription.PlanService
{
    public class PlanServicePlan : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly ILogger<PlanServicePlan> _logger;
        private readonly IModuleSoftwareService _moduleSoftwareService;

        public PlanServicePlan(
            IPlanRepository planRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            ILogger<PlanServicePlan> logger,
            IModuleSoftwareService moduleSoftwareService)
        {
            _planRepository = planRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _logger = logger;
            _moduleSoftwareService = moduleSoftwareService;
        }

        // 🔹 Get plan by ID (global + company)
        public async Task<List<PlanResponse>> GetPlansByPlanIdAsync(int planId)
        {
            int? companyId = null;

            try
            {
                // Try to get the current company context
                companyId = GetCurrentCompanyId();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get current company context. Proceeding with global plans only.");
            }

            try
            {
                var plans = await _planRepository.GetPlansByCompanyAsync(companyId);

                var filteredPlans = plans
                    .Where(p => p.PlanId == planId && (p.CompanyId == null || (companyId.HasValue && p.CompanyId == companyId)))
                    .ToList();

                if (!filteredPlans.Any())
                {
                    _logger.LogWarning("No plan found with ID {PlanId} for company context {CompanyId}", planId, companyId);
                    throw new ModuleSoftwareException($"No plan found with ID {planId}.");
                }

                _logger.LogInformation("Retrieved plan ID {PlanId} successfully for company context {CompanyId}", planId, companyId);
                return filteredPlans.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving plan with ID {PlanId} for company context {CompanyId}", planId, companyId);
                throw new ModuleSoftwareException($"Failed to retrieve plan with ID {planId}.", ex);
            }
        }
        public async Task<PlanResponse> CreatePlanResposne(PlanRequest planRequest, bool isGlobal = true)
        {
            if (planRequest == null)
                throw new ModuleSoftwareException("Plan creation request is missing.");

            try
            {
                ValidatePlanRequest(planRequest);

                // Validate modules
                var moduleSoftwareResponses = await _moduleSoftwareService.GetByModuleIdsAsync(planRequest.ModuleIds);
                if (planRequest.ModuleIds.Any() && moduleSoftwareResponses.Count != planRequest.ModuleIds.Distinct().Count())
                {
                    var foundIds = moduleSoftwareResponses.Select(m => m.ModuleId).ToList();
                    var missingIds = planRequest.ModuleIds.Except(foundIds).ToList();
                    throw new ModuleSoftwareException($"The following module IDs were not found: {string.Join(", ", missingIds)}");
                }

                int? companyId = null;
                int? createdBy = null;

                if (!isGlobal)
                {
                    companyId = GetCurrentCompanyId();
                    createdBy = GetCurrentUserId();
                }

                var plan = new Plan
                {
                    PlanName = planRequest.PlanName.Trim(),
                    Description = planRequest.Description.Trim(),
                    DurationDays = planRequest.DurationDays,
                    IsActive = planRequest.IsActive,
                    IsTrial = planRequest.IsTrial,
                    IsCustomPlan = planRequest.IsCustomPlan,
                    QuarterlyDiscountPercent = planRequest.QuarterlyDiscountPercent,
                    AnnualDiscountPercent = planRequest.AnnualDiscountPercent,
                    EmployeePricingTiers = planRequest.EmployeePricingTiers.Select(t => new EmployeePricingTier
                    {
                        TierName = t.TierName,
                        MinEmployees = t.MinEmployees,
                        MaxEmployees = t.MaxEmployees,
                        MonthlyPrice = t.MonthlyPrice
                    }).ToList(),
                    ModuleIds = planRequest.ModuleIds,
                    BillingCycle = ParseBillingCycle(planRequest.BillingCycle),
                    AutoRenew = planRequest.AutoRenew,
                    CompanyId = companyId,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };

                var createdPlan = await _planRepository.CreatePlanAsync(plan);
                _logger.LogInformation("Plan '{PlanName}' created. Global: {IsGlobal}, CompanyId: {CompanyId}, CreatedBy: {CreatedBy}",
                    createdPlan.PlanName, isGlobal, companyId, createdBy);

                return MapToResponse(createdPlan);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create plan '{PlanName}'", planRequest?.PlanName);
                throw new ModuleSoftwareException("Failed to create plan.", ex);
            }
        }

        // 🔹 Get all plans (company + global)
        public async Task<List<PlanResponse>> GetAllPlansAsync()
        {
            try
            {
                int? companyId = null;
                try
                {
                    companyId = GetCurrentCompanyId(); // don't throw if missing
                }
                catch (ModuleSoftwareException)
                {
                    // it's okay, treat as global user
                    _logger.LogWarning("Company context missing, returning global plans only.");
                }

                var plans = await _planRepository.GetPlansByCompanyAsync(companyId);

                // Filter: global (CompanyId null) + company-specific if companyId exists
                var filteredPlans = plans
                    .Where(p => p.CompanyId == null || (companyId.HasValue && p.CompanyId == companyId))
                    .ToList();

                return filteredPlans.Select(MapToResponse).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get plans");
                throw new ModuleSoftwareException("Failed to retrieve plans.", ex);
            }
        }
        public async Task<PlanResponse> UpdatePlanAsync(int planId, PlanRequest planRequest)
        {
            if (planId <= 0)
                throw new ModuleSoftwareException("Invalid plan ID.");

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            ValidatePlanRequest(planRequest);

            var plans = await _planRepository.GetPlansByCompanyAsync(companyId);
            var existingPlan = plans.FirstOrDefault(p => p.PlanId == planId);

            if (existingPlan == null)
                throw new ModuleSoftwareException("Plan not found or not accessible.");

            existingPlan.PlanName = planRequest.PlanName.Trim();
            existingPlan.Description = planRequest.Description.Trim();
            existingPlan.DurationDays = planRequest.DurationDays;
            existingPlan.IsActive = planRequest.IsActive;
            existingPlan.IsTrial = planRequest.IsTrial;
            existingPlan.IsCustomPlan = planRequest.IsCustomPlan;
            existingPlan.QuarterlyDiscountPercent = planRequest.QuarterlyDiscountPercent;
            existingPlan.AnnualDiscountPercent = planRequest.AnnualDiscountPercent;
            existingPlan.EmployeePricingTiers = planRequest.EmployeePricingTiers.Select(t => new EmployeePricingTier
            {
                TierName = t.TierName,
                MinEmployees = t.MinEmployees,
                MaxEmployees = t.MaxEmployees,
                MonthlyPrice = t.MonthlyPrice
            }).ToList();
            existingPlan.ModuleIds = planRequest.ModuleIds;
            existingPlan.BillingCycle = ParseBillingCycle(planRequest.BillingCycle);
            existingPlan.AutoRenew = planRequest.AutoRenew;
            existingPlan.UpdatedBy = userId;
            existingPlan.UpdatedAt = DateTime.UtcNow;

            var updatedPlan = await _planRepository.UpdatePlanAsync(existingPlan, planId);
            _logger.LogInformation("Plan {PlanId} updated by user {UserId}", updatedPlan.PlanId, userId);

            return MapToResponse(updatedPlan);
        }

        // === Helpers ===
        private PlanResponse MapToResponse(Plan plan)
        {
            return new PlanResponse
            {
                PlanId = plan.PlanId,
                PlanName = plan.PlanName,
                Description = plan.Description,
                EmployeePricingTiers = plan.EmployeePricingTiers.Select(t => new EmployeePricingTierResponse
                {
                    TierId = t.TierId,
                    TierName = t.TierName,
                    MinEmployees = t.MinEmployees,
                    MaxEmployees = t.MaxEmployees,
                    MonthlyPrice = t.MonthlyPrice
                }).ToList(),
                QuarterlyDiscountPercent = plan.QuarterlyDiscountPercent,
                AnnualDiscountPercent = plan.AnnualDiscountPercent,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive,
                IsTrial = plan.IsTrial,
                IsCustomPlan = plan.IsCustomPlan,
                ModuleIds = plan.ModuleIds,
                BillingCycle = plan.BillingCycle,
                AutoRenew = plan.AutoRenew,
                CompanyId = plan.CompanyId,
                CreatedAt = plan.CreatedAt,
                CreatedBy = plan.CreatedBy,
                UpdatedAt = plan.UpdatedAt,
                UpdatedBy = plan.UpdatedBy
            };
        }

        private BillingCycle ParseBillingCycle(string billingCycle)
        {
            return billingCycle?.ToLower() switch
            {
                "monthly" => BillingCycle.Monthly,
                "quarterly" => BillingCycle.Quarterly,
                "annually" or "yearly" => BillingCycle.Annually,
                _ => BillingCycle.Monthly
            };
        }

        private void ValidatePlanRequest(PlanRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.PlanName))
                errors.Add("Plan name is required.");

            if (string.IsNullOrWhiteSpace(request.Description))
                errors.Add("Description is required.");

            if (request.EmployeePricingTiers == null || !request.EmployeePricingTiers.Any())
                errors.Add("At least one employee pricing tier must be defined.");

            if (request.EmployeePricingTiers.Any(t => t.MonthlyPrice <= 0))
                errors.Add("Each pricing tier must have a valid monthly price.");

            if (request.DurationDays <= 0)
                errors.Add("Duration must be greater than zero.");

            if (errors.Any())
                throw new ModuleSoftwareException(string.Join(" | ", errors));
        }

        private int GetCurrentUserId() =>
            int.Parse(_httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                      ?? throw new ModuleSoftwareException("User context missing."));

        private int GetCurrentCompanyId() =>
            _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext)
            ?? throw new ModuleSoftwareException("Company context missing.");
    }
}
