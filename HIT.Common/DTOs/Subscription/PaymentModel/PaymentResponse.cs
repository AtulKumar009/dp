using HIT.DAL.Models.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Subscription.PaymentModel
{
    public class PaymentResponse
    {
        public int PaymentId { get; set; }
        public int SubscriptionId { get; set; }
        public int CompanyId { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }

        public string PaymentMethod { get; set; } = string.Empty; // e.g. Razorpay, Stripe, Cash
        public int PaymentStatusId { get; set; } // FK to StatusMaster
        public StatusMasterModel? PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public string TransactionId { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string Currency { get; set; } = "USD"; // or "INR" if you’ll use Razorpay later
        public string PaymentIntentId { get; set; } = string.Empty; // useful for Stripe tracking
        public bool IsRefunded { get; set; } = false;
        public DateTime? RefundDate { get; set; }
        public string ClientSecret { get; set; } = string.Empty;

    }
}
