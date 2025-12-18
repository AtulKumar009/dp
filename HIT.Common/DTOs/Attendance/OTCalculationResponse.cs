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
        public OTRateSlabMasterResponse OTRateSlab { get; set; }

        public int OTCalculationId { get; set; }

        // 🎯 Linkage
        public int EmployeeId { get; set; }
        public int AttendanceRecordId { get; set; }
        public int? ShiftId { get; set; }
        public int? PolicyId { get; set; }
        public int? OTRateSlabId { get; set; }

        // 🕒 Core OT Data
        public DateTime AttendanceDate { get; set; }
        public int OTMinutes { get; set; }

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
        public decimal OTRatePerHour { get; set; }
        public decimal OTMultiplier { get; set; }
        public decimal OTAmount { get; set; }

        // 🕵️ Audit Trail
        public int CompanyId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal? OverflowHours { get; set; }
        public decimal? OverflowAmount { get; set; }
        public string? OverflowHandlingType { get; set; }
    }
}
