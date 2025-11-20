using HIT.DAL.Models.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Subscription
{
    public interface IPaymentRepository
    {
        Task<PaymentModel> CreatePaymentAsync(PaymentModel payment);
        Task<PaymentModel?> GetPaymentByIdAsync(int paymentId);
        Task<List<PaymentModel>> GetPaymentsBySubscriptionIdAsync(int subscriptionId); // ← Plural + "s"
        Task<PaymentModel> UpdatePaymentAsync(PaymentModel payment );
        Task<PaymentModel?> GetPaymentByIntentIdAsync(string paymentIntentId);
    }
}
