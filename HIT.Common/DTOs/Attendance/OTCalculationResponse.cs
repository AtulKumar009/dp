using HIT.Common.DTOs.Policy.Compliance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class OTCalculationResponse
    {
        public OTRateSlabMasterResponse OTRateSlab;
        public double AdjustedOTHours;
        public decimal AdjustedOTAmountValue;

        public int OTCalculationId { get; set; }        // PK

        // 🎯 Linkage
        public int EmployeeId { get; set; }             // FK -> Employee
        public int AttendanceRecordId { get; set; }     // FK -> AttendanceRecord
        public int? ShiftId { get; set; }               // FK -> Shift
        public int? PolicyId { get; set; }              // FK -> AttendancePolicyMaster
        public int? OTRateSlabId { get; set; }          // FK -> OTRateSlabMaster (if applicable)

        // 🕒 Core OT Data
        public DateTime AttendanceDate { get; set; }    // Which day
        public int OTMinutes { get; set; }              // Total OT Minutes
        public decimal OTHours => Math.Round((decimal)OTMinutes / 60, 2); // Derived Hours
                                                                          // ⚡ Adjusted/Compliance OT
        public int? AdjustedOTMinutes { get; set; }
        public decimal? AdjustedOTAmount { get; set; }
        public bool AdjustmentApplied { get; set; } = false;

        // 🧾 OT slab info
        public decimal? MaxOTHours { get; set; }
        public decimal? MaxOTAmount { get; set; }
        public string OTRateType { get; set; }
        public string Notes { get; set; }

        // 💰 Amount Details
        public decimal OTRatePerHour { get; set; }      // e.g. 100/hr or multiplier base
        public decimal OTMultiplier { get; set; }       // 1x, 1.5x, 2x
        public decimal OTAmount { get; set; }           // Final OT payout

        // ⚙️ Rule/Compliance
        public bool IsHolidayOT { get; set; }           // If OT was on holiday
        public bool IsWeekendOT { get; set; }           // If OT was on weekend
        public bool IsApproved { get; set; }            // HR/Manager approved OT

        // 📅 Processing
        public bool IsProcessedToSalary { get; set; }   // Whether linked to salary
        public int? SalaryProcessId { get; set; }       // FK -> Payroll process/batch

        // 🕵️ Audit Trail
        public int CompanyId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal? OverflowHours { get; set; }
        public decimal? OverflowAmount { get; set; }
        public string? OverflowHandlingType { get; set; }
        public int? PaymentAdjustmentId { get; set; }
        public string? SalaryPeriod { get; set; }
    }
}
