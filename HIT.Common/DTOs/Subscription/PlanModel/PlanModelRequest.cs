using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Subscription.PlanModel
{
    public class EmployeePricingTierRequest
    {
        public string TierName { get; set; } = string.Empty; // "1-20 Employees"
        public int MinEmployees { get; set; }
        public int? MaxEmployees { get; set; }
        public decimal MonthlyPrice { get; set; }
    }

    public class PlanRequest
    {
        public string PlanName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Employee tier-based pricing
        public List<EmployeePricingTierRequest> EmployeePricingTiers { get; set; } = new();

        // Discounts
        public decimal QuarterlyDiscountPercent { get; set; } = 0;
        public decimal AnnualDiscountPercent { get; set; } = 10;

        public int DurationDays { get; set; } = 30;
        public bool IsActive { get; set; } = true;
        public bool IsTrial { get; set; } = false;
        public bool IsCustomPlan { get; set; } = false;
        public List<int> ModuleIds { get; set; } = new();
        public string BillingCycle { get; set; } = "Monthly";
        public bool AutoRenew { get; set; } = true;
    }

}
