using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Subscription
{
    public enum BillingCycle { Monthly, Quarterly, Annually }

    public class Plan : AuditInfo
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Employee Size Based Pricing
        public List<EmployeePricingTier> EmployeePricingTiers { get; set; } = new();

        // Bulk discounts for commitment
        public decimal QuarterlyDiscountPercent { get; set; } = 0;
        public decimal AnnualDiscountPercent { get; set; } = 10; // 10% off for annual payment

        public int DurationDays { get; set; } = 30;
        public bool IsActive { get; set; } = true;
        public bool IsTrial { get; set; } = false;
        public bool IsCustomPlan { get; set; } = false;
        public List<int> ModuleIds { get; set; } = new();
        public BillingCycle BillingCycle { get; set; } = BillingCycle.Monthly;
        public bool AutoRenew { get; set; } = true;
        public int? CompanyId { get; set; }

    }

    public class EmployeePricingTier
    {
        public int TierId { get; set; }
        public string TierName { get; set; } = string.Empty; // e.g., "1-20 Employees", "21-50 Employees"
        public int MinEmployees { get; set; }
        public int? MaxEmployees { get; set; } // null for unlimited
        public decimal MonthlyPrice { get; set; }
    }
}
