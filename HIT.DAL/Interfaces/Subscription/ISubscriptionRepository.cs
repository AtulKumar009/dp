using HIT.DAL.Models;
using HIT.DAL.Models.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Subscription
{
    public interface ISubscriptionRepository
    {
        Task<SubscriptionModel> CreateSubscriptionAsync(SubscriptionModel subscription);
        Task<SubscriptionModel?> GetSubscriptionByIdAsync(int subscriptionId);
        Task<List<SubscriptionModel>> GetSubscriptionsByUserIdAsync(int userId); // ← Plural + "s"
        Task<SubscriptionModel> UpdateSubscriptionAsync(SubscriptionModel subscription );
        Task<UserTrial?> GetTrialByUserIdAsync(int userId);
        Task<SubscriptionModel?> GetActiveSubscriptionByUserIdAsync(int userId);
    }
}
