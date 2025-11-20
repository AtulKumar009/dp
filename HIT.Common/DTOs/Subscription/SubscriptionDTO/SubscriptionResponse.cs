using HIT.DAL.Models.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Subscription.SubscriptionDTO
{
    public class SubscriptionResponse
    {
        public int SubscriptionId { get; set; }
        public int UserId { get; set; }           // who subscribed
        public int PlanId { get; set; }
        public int CompanyId { get; set; }        // which company this belongs to

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        public bool IsTrial { get; set; } = false;
        public bool IsOneTimePayment { get; set; }
        public string Currency { get; set; } = "INR";



        // 🔗 Which modules this sub actually covers
        public List<int> ActiveModuleIds { get; set; } = new();

        // 💰 For pricing calculation
        public int EmployeeCount { get; set; }          // determines which tier applies
        public decimal BaseAmount { get; set; }         // price before discount
        public decimal DiscountApplied { get; set; }    // value of discount
        public decimal FinalAmount { get; set; }        // total payable

        // 🧾 Billing details
        public string BillingCycle { get; set; } = "Monthly";
        // Audit
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

       
    }
}
