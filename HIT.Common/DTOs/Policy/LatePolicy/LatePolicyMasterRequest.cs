using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.LatePolicy
{
    public class LatePolicyMasterRequest
    {
        public string PolicyName { get; set; }
        public string? Description { get; set; }

        // Validity
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;

        // Core Rules
        public int GraceMinutesPerDay { get; set; }
        public int MaxGraceOccurrences { get; set; }
        public int LateThresholdMinutes { get; set; }
        public int MaxLateAllowedPerMonth { get; set; }

        // Penalties
        public bool DeductHalfDay { get; set; }
        public bool DeductFullDay { get; set; }
        public decimal? DeductionAmount { get; set; }
        public string? DeductionType { get; set; }

        // Leave/CompOff
        public bool AutoAdjustWithLeave { get; set; }
        public bool AllowCompOffAdjustment { get; set; }
        public string? LeaveAdjustmentPriority { get; set; }

        // Escalation
        public int? EscalationLevel { get; set; }
        public bool NotifyManager { get; set; }
        public bool NotifyHR { get; set; }
        public bool NotifyPayroll { get; set; }

        // Flexibility
        public bool AllowWorkFromHomeAdjustment { get; set; }
        public bool AllowShiftSwap { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

        // 🔗 Mapping IDs (instead of nested objects)
        public List<int> WorkTypeIds { get; set; } = new();
        public List<int> ShiftIds { get; set; } = new();
        public List<int> DepartmentIds { get; set; } = new();
        public List<int> LocationIds { get; set; } = new();
    }
}
