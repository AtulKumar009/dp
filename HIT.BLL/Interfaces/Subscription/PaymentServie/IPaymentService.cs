using HIT.Common.DTOs.Subscription.PaymentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Subscription.PaymentServie
{
    public interface IPaymentService
    {
        // Create a payment for a user's active subscription
        Task<PaymentResponse> CreatePaymentAsync(); // userId from token

        // Retrieve payment by ID
        Task<PaymentResponse?> GetPaymentByIdAsync(int paymentId);

        // Retrieve all payments for a subscription
        Task<List<PaymentResponse>> GetPaymentsBySubscriptionIdAsync(int subscriptionId);

        // Retrieve payment by Stripe PaymentIntentId
        Task<PaymentResponse?> GetPaymentByIntentIdAsync(string paymentIntentId);

        // Update payment status (e.g., after Stripe webhook)
        Task<PaymentResponse> UpdatePaymentStatusAsync(string paymentIntentId, int newStatusId, string? transactionId = null);
        Task<PaymentResponse> ConfirmPaymentAsync(string paymentIntentId);
    }
}
