using HIT.DAL.Models.Subscription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Subscription.PlanModel
{

    public class EmployeePricingTierResponse
    {
        public int TierId { get; set; }
        public string TierName { get; set; } = string.Empty;
        public int MinEmployees { get; set; }
        public int? MaxEmployees { get; set; }
        public decimal MonthlyPrice { get; set; }
    }

    public class PlanResponse
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public List<EmployeePricingTierResponse> EmployeePricingTiers { get; set; } = new();

        public decimal QuarterlyDiscountPercent { get; set; }
        public decimal AnnualDiscountPercent { get; set; }

        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
        public bool IsTrial { get; set; }
        public bool IsCustomPlan { get; set; }
        public List<int> ModuleIds { get; set; } = new();
        public BillingCycle BillingCycle { get; set; }
        public bool AutoRenew { get; set; }
        public int? CompanyId { get; set; }

        // Audit
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
