using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.PF
{
    public class PFSettings
    {
        public List<string>? AppliesOnComponents;

        public int PFSettingsId { get; set; }
        public int CompanyId { get; set; }
        public bool IsPfEnabled { get; set; }

        // Calculation type: percentage or fixed
        public string CalculationType { get; set; }   // Enum: "percentage", "fixed"

        public decimal? Percentage { get; set; }
        public decimal? FixedAmount { get; set; }

        // Salary basis
        public string AppliesOn { get; set; }         // Enum: "basic", "gross", "custom_formula"
        public string? CustomFormula { get; set; }

        // Contribution splits
        public decimal EmployeeShare { get; set; }
        public decimal EmployerShare { get; set; }

        // Rules
        public decimal? WageLimit { get; set; }
        public bool IsRestrictedToWageLimit { get; set; }
        public int? MinServiceMonths { get; set; }
        public string RoundingMethod { get; set; }    // Enum: "up", "down", "nearest"

        // Versioning
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }= DateTime.Now;

        public string UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }= DateTime.UtcNow;
    }
}
