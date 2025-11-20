using HIT.Common.DTOs.Subscription.SubscriptionDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.SubscriptionService
{
    public interface IUserSubscriptionService
    {
        Task<SubscriptionResponse> CreateSubscriptionAsync(SubscriptionRequest request);
        Task<SubscriptionResponse?> GetSubscriptionByIdAsync(int subscriptionId);
        Task<List<SubscriptionResponse>> GetSubscriptionsByUserIdAsync(int userId);
        Task<SubscriptionResponse> UpdateSubscriptionAsync(int subscriptionId, SubscriptionRequest request);
    }

    public interface IOwnerSubscriptionService
    {
        Task<List<SubscriptionResponse>> GetSubscriptionsByUserIdAsync(int userId);
        Task<List<SubscriptionResponse>> GetAllSubscriptionsAsync();
    }
}
