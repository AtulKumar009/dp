using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Work_Type
{
    public class WorkTypeMasterResponse
    {
        public int WorkTypeId { get; set; }
        public string WorkTypeName { get; set; } = string.Empty;
        public string? Description { get; set; }

        // 🔑 References to dynamic masters
        public int CategoryId { get; set; }
        public int EmploymentTypeId { get; set; }
        public int WorkNatureId { get; set; }

        // ⏱ Shift / Time related
        public int? ShiftId { get; set; }                     // FK → Shift.Id
        public decimal WorkHoursPerDay { get; set; } = 8.00m;
        public decimal? BreakHours { get; set; }
        public bool OvertimeApplicable { get; set; } = false;
        public int? OTRateSlabId { get; set; }                // FK → OTRateSlabMaster.OTRateSlabId
        public int? WeekendPolicyId { get; set; }             // FK → WeekendPolicyMaster.WeekendPolicyId

        // 💰 Payroll / Compensation
        public int? PayScheduleId { get; set; }               // FK → PaySchedule.Id
        public decimal? MinWageRate { get; set; }
        public bool IsPieceRateApplicable { get; set; } = false;
        public int? PieceRateFormulaId { get; set; }

        // ⚖️ Compliance / Legal
        public int? ComplianceGroupId { get; set; }
        public bool UnionApplicable { get; set; } = false;
        public bool FactoryActCoverage { get; set; } = false;
        public bool PFApplicable { get; set; } = false;
        public bool ESIApplicable { get; set; } = false;
        public int? LeavePolicyId { get; set; }

        // 🟢 System Fields
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CompanyId { get; set; }

    }
}
