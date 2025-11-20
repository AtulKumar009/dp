using System;

namespace HIT.DAL.Models.Policy.Compliance
{
    public class OTCalculation
    {
        public int OTCalculationId { get; set; } // 🔑 Primary Key

        // 🎯 Core Linkages
        public int EmployeeId { get; set; }               // FK -> Employee
        public int AttendanceRecordId { get; set; }       // FK -> AttendanceRecord
        public int? ShiftId { get; set; }                 // FK -> Shift
        public int? PolicyId { get; set; }                // FK -> AttendancePolicyMaster
        public int? OTRateSlabId { get; set; }            // FK -> OTRateSlabMaster

        // 🕒 OT Duration & Core Data
        public DateTime AttendanceDate { get; set; }      // OT Date
        public int OTMinutes { get; set; }                // Raw OT minutes
        public decimal OTHours => Math.Round((decimal)OTMinutes / 60, 2); // Derived OT Hours

        // 💰 OT Calculation
        public decimal? OTRatePerHour { get; set; }        // Hourly rate or derived rate
        public decimal? OTMultiplier { get; set; }         // 1x / 1.5x / 2x
        public decimal OTAmount { get; set; }             // Total OT Pay

        // ⚡ Adjusted OT (post-policy)
        public int? AdjustedOTMinutes { get; set; }
        public decimal? AdjustedOTAmount { get; set; }
        public bool AdjustmentApplied { get; set; } = false;

        // 🧾 OT Slab Info
        public decimal? MaxOTHours { get; set; }
        public decimal? MaxOTAmount { get; set; }
        public string? OTRateType { get; set; }           // Hourly / Fixed / Multiplier
        public string? Notes { get; set; }                // Remarks / Comments

        // 🧮 Overflow / Compliance Handling
        public string? OverflowHandlingType { get; set; } // e.g., "CarryForward", "Cap", "ConvertToLeave"
        public int? OverflowPolicyId { get; set; }
        public string? OverflowFormula { get; set; }
        public bool? IncludeOverflowInPayroll { get; set; }

        // 🧩 Slab Metadata (historical reference)
        public DateTime SlabEffectiveFrom { get; set; }
        public DateTime? SlabEffectiveTo { get; set; }
        public string? SlabCalculationFormula { get; set; }
        public int? SlabGraceMinutesBeforeOT { get; set; }
        public int? SlabSpecialAllowancePolicyId { get; set; }
        public int? SlabBonusPolicyId { get; set; }
        public int? SlabComplianceId { get; set; }
        public bool? SlabIsEnabled { get; set; }
        public bool? SlabIsDeleted { get; set; }
        public int? SlabCreatedBy { get; set; }
        public DateTime SlabCreatedDate { get; set; }
        public int? SlabUpdatedBy { get; set; }
        public DateTime? SlabUpdatedDate { get; set; }

        // ⚙️ Compliance Flags
        public bool IsHolidayOT { get; set; }
        public bool IsWeekendOT { get; set; }
        public bool IsApproved { get; set; }

        // 📅 Payroll Processing
        public bool IsProcessedToSalary { get; set; }
        public int? SalaryProcessId { get; set; }
        public string? SalaryPeriod { get; set; }         // e.g. "2025-10"

        // 🧠 Additional Metadata (JSON for dynamic configs)
        public string? AdditionalMetadataJson { get; set; }

        // 🕵️ Audit Trail
        public int CompanyId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }

        public decimal? SlabFromHours { get; set; }
        public decimal? SlabToHours { get; set; }

        public decimal? OverflowHours { get; set; }      // extra OT hours
        public decimal? OverflowAmount { get; set; }    // extra OT amount
        public int? PaymentAdjustmentId { get; set; }   // bonus/adjustment policy link
    }
}
