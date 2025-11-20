using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.Compliance
{
    public class PaymentAdjustmentMaster
    {
        public int PaymentAdjustmentId { get; set; }                  // PK

        public string PaymentType { get; set; }                       // "Bonus", "SpecialAllowance", or custom user-defined

        public int? ComplianceId { get; set; }                        // FK to ComplianceMaster (optional)

        public int? OTRateSlabId { get; set; }

        // FK to link with OT slab if needed



        public decimal MaxAllowedAmount { get; set; }                 // Max cap on this payment component

        public bool IsActive { get; set; } = true;                    // Enable/disable toggle

        public bool IsUserSelectable { get; set; } = true;            // Can user choose this during payment splitting?

        public string? Description { get; set; }                      // Optional notes

        public string? CalculationFormula { get; set; }               // Formula for custom calc (if needed)

        public string? AdditionalMetadataJson { get; set; }           // For future-proof config (JSON blob)

        public int? ExecutionOrder { get; set; }                       // Priority for applying payments in calculations

        public string? PaymentCalculationType { get; set; }           // "Fixed", "Multiplier", "Formula", etc.

        public bool? IsTaxable { get; set; }                           // Does this component attract tax?

        public bool? IsRecurring { get; set; }                         // Monthly, yearly, or one-time?

        public DateTime? EffectiveFrom { get; set; }                   // Validity period start

        public DateTime? EffectiveTo { get; set; }                     // Validity period end

        public int? LinkedPaymentAdjustmentId { get; set; }            // Link to another payment component (for hierarchies or dependencies)

        public int CreatedBy { get; set; }                           // Audit trail user

        public DateTime CreatedDate { get; set; }                       // Audit trail date

        public int? UpdatedBy { get; set; }                          // Audit trail user

        public DateTime? UpdatedDate { get; set; }                      // Audit trail date
    }
}
