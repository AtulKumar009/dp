using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces;
using HIT.BLL.Interfaces.Subscription.PlanModelInterface;
using HIT.BLL.Interfaces.SubscriptionService;
using HIT.Common.DTOs.Subscription.SubscriptionDTO;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models.Subscription;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Subscription.SubscriptionService
{
    public class UserSubscriptionService : IUserSubscriptionService
    {

        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;
        private readonly IPlanService _planService;
        private readonly IAuthService _authService;
        private readonly ILogger<UserSubscriptionService> _logger;


        public UserSubscriptionService(
            ISubscriptionRepository subscriptionRepository,
            IHttpContextAccessor httpContextAccessor,
            ITokenHelper tokenHelper,
            IPlanService planService,
            IAuthService authService,
            ILogger<UserSubscriptionService> logger


            )
        {
            _subscriptionRepository = subscriptionRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
            _planService = planService;
            _authService = authService;
            _logger = logger;
        }

        public async Task<SubscriptionResponse> CreateSubscriptionAsync(SubscriptionRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            ValidateSubscriptionRequest(request);

            int companyId = GetCurrentCompanyId();
            int userId = GetCurrentUserId();

            try
            {
                // 1️⃣ Get employee count
                var userEmployees = await _authService.GetAllEmployeesByUserIdAsync(userId);
                int employeeCount = userEmployees.Employees.Count;

                // 2️⃣ Get plan
                var planExistList = await _planService.GetPlansByPlanIdAsync(request.PlanId);
                var planExist = planExistList.FirstOrDefault();
                if (planExist == null)
                    throw new ModuleSoftwareException($"Plan with ID {request.PlanId} does not exist.");

                // 3️⃣ Check max tier
                int maxTier = (planExist.EmployeePricingTiers?.Max(t => t.MaxEmployees ?? int.MaxValue)) ?? 0;
                if (employeeCount > maxTier)
                    throw new ModuleSoftwareException(
                        $"Your employee count ({employeeCount}) exceeds the maximum allowed ({maxTier}) for the selected plan. " +
                        "Please select a different plan or request a customized plan."
                    );

                // 4️⃣ Pick correct pricing tier
                var tier = planExist.EmployeePricingTiers
                    .OrderBy(t => t.MinEmployees)
                    .FirstOrDefault(t => employeeCount >= t.MinEmployees && (t.MaxEmployees == null || employeeCount <= t.MaxEmployees));
                var ApplyedModules = planExist.ModuleIds;
                var lidetime = planExist.DurationDays;
                var billingCycle = planExist.BillingCycle;
                var billingCycleCalculation =planExist.BillingCycle;
                DateTime startDate = DateTime.UtcNow;
                DateTime endDate = lidetime > 0
                    ? startDate.AddDays(lidetime)
                    : DateTime.MaxValue; // Lifetime plan
                var active = planExist.IsActive;
                if (tier == null)
                    throw new ModuleSoftwareException("No pricing tier found for your employee count.");
                var isOneTimePayment = request.IsOneTimePayment;

                // 5️⃣ Calculate amounts
                decimal baseAmount = tier.MonthlyPrice;
                decimal discount = 0;

               
                // 7️⃣ Apply discounts
                if (isOneTimePayment)
                {
                    // Apply annual discount for one-time upfront payment
                    baseAmount *= 12;
                    discount = (baseAmount * planExist.AnnualDiscountPercent) / 100;
                }
                else
                {
                    switch (billingCycle)
                    {
                        case BillingCycle.Quarterly:
                            baseAmount *= 3;
                            discount = (baseAmount * planExist.QuarterlyDiscountPercent) / 100;
                            break;
                        case BillingCycle.Annually:
                            baseAmount *= 12;
                            discount = (baseAmount * planExist.AnnualDiscountPercent) / 100;
                            break;
                        case BillingCycle.Monthly:
                        default:
                            discount = 0;
                            break;
                    }
                }


                decimal finalAmount = baseAmount - discount;

                // 6️⃣ Build SubscriptionModel
                var subscription = new SubscriptionModel
                {
                    UserId = userId,
                    CompanyId = companyId,
                    PlanId = request.PlanId,
                    StartDate = startDate,
                    EndDate = endDate,
                    IsActive = active,
                    IsTrial = request.IsTrial,
                    IsOneTimePayment = isOneTimePayment,
                    ActiveModuleIds = ApplyedModules,
                    Currency=request.Currency,
                    EmployeeCount = employeeCount,
                    BaseAmount = baseAmount,
                    DiscountApplied = discount,
                    FinalAmount = finalAmount,
                    BillingCycle = billingCycle,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId  
                };

                // 7️⃣ Save in repository
                var createdSubscription = await _subscriptionRepository.CreateSubscriptionAsync(subscription);

                // 8️⃣ Map to response DTO
                var response = new SubscriptionResponse
                {
                    SubscriptionId = createdSubscription.SubscriptionId,
                    UserId = createdSubscription.UserId,
                    PlanId = createdSubscription.PlanId,
                    CompanyId = createdSubscription.CompanyId,
                    StartDate = createdSubscription.StartDate,
                    EndDate = createdSubscription.EndDate,
                    IsActive = createdSubscription.IsActive,
                    IsTrial = createdSubscription.IsTrial,
                    Currency= createdSubscription.Currency,
                    IsOneTimePayment =createdSubscription.IsOneTimePayment,
                    ActiveModuleIds = createdSubscription.ActiveModuleIds,
                    EmployeeCount = createdSubscription.EmployeeCount,
                    BaseAmount = createdSubscription.BaseAmount,
                    DiscountApplied = createdSubscription.DiscountApplied,
                    FinalAmount = createdSubscription.FinalAmount,
                    BillingCycle = createdSubscription.BillingCycle.ToString()
                };

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating subscription for User {UserId}.", userId);
                throw new ModuleSoftwareException("Error creating subscription.", ex);
            }
        }
         public async Task<List<SubscriptionResponse>> GetSubscriptionsByUserIdAsync(int userId)
        {
            int userintId = GetCurrentUserId();

            try
            {
                var subscriptions = await _subscriptionRepository.GetSubscriptionsByUserIdAsync(userId);
                var responseList = subscriptions.Select(subscription => new SubscriptionResponse
                {
                    SubscriptionId = subscription.SubscriptionId,
                    UserId = subscription.UserId,
                    PlanId = subscription.PlanId,
                    CompanyId = subscription.CompanyId,
                    StartDate = subscription.StartDate,
                    EndDate = subscription.EndDate,
                    IsActive = subscription.IsActive,
                    Currency= subscription.Currency,
                    IsTrial = subscription.IsTrial,
                    IsOneTimePayment = subscription.IsOneTimePayment,
                    ActiveModuleIds = subscription.ActiveModuleIds,
                    EmployeeCount = subscription.EmployeeCount,
                    BaseAmount = subscription.BaseAmount,
                    DiscountApplied = subscription.DiscountApplied,
                    FinalAmount = subscription.FinalAmount,
                    BillingCycle = subscription.BillingCycle.ToString()
                }).ToList();
                return responseList;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching subscriptions for User {UserId}.", userId);
                throw new ModuleSoftwareException("Error retrieving subscriptions.", ex);
            }
        }
        public async Task<SubscriptionResponse?> GetSubscriptionByIdAsync(int subscriptionId)
        {
            if (subscriptionId <= 0)
                throw new ModuleSoftwareException("Subscription ID must be a valid positive number.");

            int userId = GetCurrentUserId();

            try
            {
                var subscription = await _subscriptionRepository.GetSubscriptionByIdAsync(subscriptionId);

                if (subscription == null)
                {
                    _logger.LogInformation("Subscription with ID {SubscriptionId} not found for User {UserId}.", subscriptionId, userId);
                    return null; // or throw if you prefer
                }

                var response = new SubscriptionResponse
                {
                    SubscriptionId = subscription.SubscriptionId,
                    UserId = subscription.UserId,
                    PlanId = subscription.PlanId,
                    CompanyId = subscription.CompanyId,
                    StartDate = subscription.StartDate,
                    EndDate = subscription.EndDate,
                    Currency= subscription.Currency,
                    IsActive = subscription.IsActive,
                    IsTrial = subscription.IsTrial,
                    ActiveModuleIds = subscription.ActiveModuleIds,
                    EmployeeCount = subscription.EmployeeCount,
                    BaseAmount = subscription.BaseAmount,
                    DiscountApplied = subscription.DiscountApplied,
                    FinalAmount = subscription.FinalAmount,
                    BillingCycle = subscription.BillingCycle.ToString()
                };

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching subscription ID {SubscriptionId} for User {UserId}.", subscriptionId, userId);
                throw new ModuleSoftwareException("Error retrieving subscription.", ex);
            }
        }

        public async Task<SubscriptionResponse> UpdateSubscriptionAsync(int subscriptionId, SubscriptionRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            ValidateSubscriptionRequest(request);

            int userId = GetCurrentUserId();
            int companyId = GetCurrentCompanyId();

            var existingSubscription = await _subscriptionRepository.GetSubscriptionByIdAsync(subscriptionId);
            if (existingSubscription == null)
                throw new ModuleSoftwareException($"Subscription with ID {subscriptionId} does not exist.");

            // 🔹 Only change planId and payment choice
            if (existingSubscription.PlanId != request.PlanId || existingSubscription.IsOneTimePayment != request.IsOneTimePayment)
            {
                var planExistList = await _planService.GetPlansByPlanIdAsync(request.PlanId);
                var planExist = planExistList.FirstOrDefault();
                if (planExist == null)
                    throw new ModuleSoftwareException($"Plan with ID {request.PlanId} does not exist.");

                var userEmployees = await _authService.GetAllEmployeesByUserIdAsync(userId);
                int employeeCount = userEmployees.Employees.Count;

                var tier = planExist.EmployeePricingTiers
                    .OrderBy(t => t.MinEmployees)
                    .FirstOrDefault(t => employeeCount >= t.MinEmployees && (t.MaxEmployees == null || employeeCount <= t.MaxEmployees));

                if (tier == null)
                    throw new ModuleSoftwareException("No pricing tier found for your employee count.");

                // Calculate amount based on plan and payment choice
                decimal baseAmount = tier.MonthlyPrice;
                decimal discount = 0;

                if (request.IsOneTimePayment)
                {
                    baseAmount *= 12;
                    discount = (baseAmount * planExist.AnnualDiscountPercent) / 100;
                }
                else
                {
                    switch (planExist.BillingCycle)
                    {
                        case BillingCycle.Quarterly:
                            baseAmount *= 3;
                            discount = (baseAmount * planExist.QuarterlyDiscountPercent) / 100;
                            break;
                        case BillingCycle.Annually:
                            baseAmount *= 12;
                            discount = (baseAmount * planExist.AnnualDiscountPercent) / 100;
                            break;
                    }
                }

                existingSubscription.PlanId = request.PlanId;
                existingSubscription.IsOneTimePayment = request.IsOneTimePayment;
                existingSubscription.BaseAmount = baseAmount;
                existingSubscription.DiscountApplied = discount;
                existingSubscription.FinalAmount = baseAmount - discount;
                existingSubscription.Currency= request.Currency;
                existingSubscription.BillingCycle = planExist.BillingCycle;
                existingSubscription.ActiveModuleIds = planExist.ModuleIds;
                existingSubscription.UpdatedAt = DateTime.UtcNow;
                existingSubscription.UpdatedBy = userId;

                var updatedSubscription = await _subscriptionRepository.UpdateSubscriptionAsync(existingSubscription);

                return new SubscriptionResponse
                {
                    SubscriptionId = updatedSubscription.SubscriptionId,
                    UserId = updatedSubscription.UserId,
                    PlanId = updatedSubscription.PlanId,
                    CompanyId = updatedSubscription.CompanyId,
                    StartDate = updatedSubscription.StartDate,
                    EndDate = updatedSubscription.EndDate,
                    IsActive = updatedSubscription.IsActive,
                    IsTrial = updatedSubscription.IsTrial,
                    Currency= updatedSubscription.Currency,
                    IsOneTimePayment = updatedSubscription.IsOneTimePayment,
                    ActiveModuleIds = updatedSubscription.ActiveModuleIds,
                    EmployeeCount = updatedSubscription.EmployeeCount,
                    BaseAmount = updatedSubscription.BaseAmount,
                    DiscountApplied = updatedSubscription.DiscountApplied,
                    FinalAmount = updatedSubscription.FinalAmount,
                    BillingCycle = updatedSubscription.BillingCycle.ToString()
                };
            }

            // If nothing changed, return the same subscription
            return new SubscriptionResponse
            {
                SubscriptionId = existingSubscription.SubscriptionId,
                UserId = existingSubscription.UserId,
                PlanId = existingSubscription.PlanId,
                CompanyId = existingSubscription.CompanyId,
                StartDate = existingSubscription.StartDate,
                EndDate = existingSubscription.EndDate,
                IsActive = existingSubscription.IsActive,
                IsTrial = existingSubscription.IsTrial,
                Currency= existingSubscription.Currency,
                IsOneTimePayment = existingSubscription.IsOneTimePayment,
                ActiveModuleIds = existingSubscription.ActiveModuleIds,
                EmployeeCount = existingSubscription.EmployeeCount,
                BaseAmount = existingSubscription.BaseAmount,
                DiscountApplied = existingSubscription.DiscountApplied,
                FinalAmount = existingSubscription.FinalAmount,
                BillingCycle = existingSubscription.BillingCycle.ToString()
            };
        }












        private void ValidateSubscriptionRequest(SubscriptionRequest request)
        {
            if (request == null)
                throw new ModuleSoftwareException("Subscription request cannot be null.");

            var errors = new List<string>();

           

            if (request.PlanId <= 0)
                errors.Add("Plan ID is required and must be valid.");

           

          

           

            if (errors.Any())
                throw new ModuleSoftwareException($"Subscription validation failed: {string.Join("; ", errors)}");
        }


        private int GetCurrentUserId() =>
         int.Parse(_httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? throw new ModuleSoftwareException("User context missing."));

        private int GetCurrentCompanyId() =>
            _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext)
            ?? throw new ModuleSoftwareException("Company context missing.");

    }
}
