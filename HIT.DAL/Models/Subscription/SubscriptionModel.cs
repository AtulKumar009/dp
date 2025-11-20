using HIT.DAL.Models.Base;
using HIT.DAL.Models.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Subscription
{
    public class SubscriptionModel : AuditInfo
    {
        public int SubscriptionId { get; set; }
        public int UserId { get; set; }
        public int PlanId { get; set; }
        public int CompanyId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsOneTimePayment { get; set; } = false;
        public bool IsTrial { get; set; } = false;

        // 🔗 Add this for Dapper mapping
        public string ActiveModuleIdsRaw { get; set; } = "";

        // 🔗 This is what your app will use
        public List<int> ActiveModuleIds { get; set; } = new();

        public int EmployeeCount { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal DiscountApplied { get; set; }
        public decimal FinalAmount { get; set; }
        public BillingCycle BillingCycle { get; set; } = BillingCycle.Monthly;
        public string Currency { get; set; } = "INR";
    }
}
