using HIT.BLL.Exceptions;
using HIT.BLL.Interfaces.SubscriptionService;
using HIT.Common.DTOs.Subscription.SubscriptionDTO;
using HIT.DAL.Interfaces.Subscription;
using HIT.DAL.Models.Subscription;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.BLL.Services.Subscription.SubscriptionService
{
    public class OwnerSubscriptionService : IOwnerSubscriptionService
    {
        private readonly ISubscriptionRepository _subscriptionRepository;
        private readonly ILogger<OwnerSubscriptionService> _logger;

        public OwnerSubscriptionService(
            ISubscriptionRepository subscriptionRepository,
            ILogger<OwnerSubscriptionService> logger
        )
        {
            _subscriptionRepository = subscriptionRepository;
            _logger = logger;
        }

        public async Task<List<SubscriptionResponse>> GetSubscriptionsByUserIdAsync(int userId)
        {
            if (userId <= 0)
                throw new ModuleSoftwareException("Invalid User ID provided.");

            try
            {
                _logger.LogInformation("Fetching subscriptions for User ID: {UserId}", userId);

                var subscriptions = await _subscriptionRepository.GetSubscriptionsByUserIdAsync(userId);

                if (subscriptions == null || !subscriptions.Any())
                {
                    _logger.LogInformation("No subscriptions found for User ID {UserId}.", userId);
                    return new List<SubscriptionResponse>();
                }

                var responseList = subscriptions.Select(s => new SubscriptionResponse
                {
                    SubscriptionId = s.SubscriptionId,
                    UserId = s.UserId,
                    PlanId = s.PlanId,
                    CompanyId = s.CompanyId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    IsActive = s.IsActive,
                    IsTrial = s.IsTrial,
                    ActiveModuleIds = s.ActiveModuleIds,
                    EmployeeCount = s.EmployeeCount,
                    BaseAmount = s.BaseAmount,
                    DiscountApplied = s.DiscountApplied,
                    FinalAmount = s.FinalAmount,
                    BillingCycle = s.BillingCycle.ToString()
                }).ToList();

                _logger.LogInformation("Successfully fetched {Count} subscriptions for User ID {UserId}.", responseList.Count, userId);

                return responseList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching subscriptions for User ID {UserId}.", userId);
                throw new ModuleSoftwareException("Error fetching subscriptions by user ID.", ex);
            }
        }

        public async Task<List<SubscriptionResponse>> GetAllSubscriptionsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all subscriptions (owner-level).");

                // Hypothetical repository method to get all subs.
                // If not available, you can extend the repo with GetAllSubscriptionsAsync().
                var allSubscriptions = await _subscriptionRepository.GetSubscriptionsByUserIdAsync(0);
                // Using 0 as a placeholder if your repo filters internally by userId > 0

                if (allSubscriptions == null || !allSubscriptions.Any())
                {
                    _logger.LogInformation("No subscriptions found in the system.");
                    return new List<SubscriptionResponse>();
                }

                var responseList = allSubscriptions.Select(s => new SubscriptionResponse
                {
                    SubscriptionId = s.SubscriptionId,
                    UserId = s.UserId,
                    PlanId = s.PlanId,
                    CompanyId = s.CompanyId,
                    StartDate = s.StartDate,
                    EndDate = s.EndDate,
                    IsActive = s.IsActive,
                    IsTrial = s.IsTrial,
                    ActiveModuleIds = s.ActiveModuleIds,
                    EmployeeCount = s.EmployeeCount,
                    BaseAmount = s.BaseAmount,
                    DiscountApplied = s.DiscountApplied,
                    FinalAmount = s.FinalAmount,
                    BillingCycle = s.BillingCycle.ToString()
                }).ToList();

                _logger.LogInformation("Successfully fetched {Count} total subscriptions.", responseList.Count);

                return responseList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all subscriptions.");
                throw new ModuleSoftwareException("Error fetching all subscriptions.", ex);
            }
        }
    }
}
