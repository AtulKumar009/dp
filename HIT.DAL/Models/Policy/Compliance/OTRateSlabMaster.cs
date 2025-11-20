using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.Compliance
{
    public class OTRateSlabMaster
    {
        public int OTRateSlabId { get; set; }                  // PK
        public int ComplianceId { get; set; }                  // FK to ComplianceMaster

        // 🔢 Slab Definition
        public decimal FromHours { get; set; }                 // Starting point for OT slab
        public decimal ToHours { get; set; }                   // End point for OT slab (null for "no limit")
        public decimal RatePerHour { get; set; }               // Amount per OT hour
        public string RateType { get; set; }                   // FIXED / MULTIPLIER
        public decimal? MultiplierValue { get; set; }          // 1.5x, 2x etc.
        public decimal? OTMultiplier { get; set; }


        // ⏳ Grace & Delay
        public int? GraceMinutesBeforeOT { get; set; }         // OT starts after X mins delay

        // 📅 Validity & Linking
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public int? SpecialAllowancePolicyId { get; set; }     // FK to special allowance policy
        public int? BonusPolicyId { get; set; }                // FK to bonus policy

        // 🛠️ Advanced Config
        public string? CalculationFormula { get; set; }        // Future-proof formula storage
        public string? AdditionalMetadataJson { get; set; }    // Any other JSON config

        public decimal? MaxOTHours { get; set; }                     // Max OT cap (e.g., 8 hours)
        public string? OverflowHandlingType { get; set; }            // "SpecialAllowance", "Bonus", "Ignore"
        public int? OverflowPolicyId { get; set; }                   // Links to SpecialAllowance or Bonus
        public string? OverflowFormula { get; set; }                 // Custom formula for overflow
        public bool IncludeOverflowInPayroll { get; set; }           // Whether to push overflow into salary


        // 📌 Audit & Control
        public bool IsEnabled { get; set; }
        public bool IsDeleted { get; set; }
        public string? Notes { get; set; }                     // Optional admin notes
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
