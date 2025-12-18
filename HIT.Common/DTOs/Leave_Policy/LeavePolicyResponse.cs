using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Leave_Policy
{
    public class LeavePolicyResponse
    {
        public int LeavePolicyId { get; set; }
        public int CompanyId { get; set; }

        public string PolicyName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }

        public List<int> ApplicableLeaveTypeIds { get; set; } = new();
        public List<int> ApplicableHolidayListIds { get; set; } = new();
        public List<int> ApplicableWeekendPolicyIds { get; set; } = new();
        public List<int> ApplicableDepartmentIds { get; set; } = new();
        public List<int> ApplicableDesignationIds { get; set; } = new();
        public List<int> ApplicableGradeIds { get; set; } = new();
        public List<int> ApplicableRoleIds { get; set; } = new();
        public List<int> ApplicableWorkLocationIds { get; set; } = new();
        public List<int> ApplicableShiftIds { get; set; } = new();
        public List<int> ApplicableEmploymentTypeIds { get; set; } = new();

        public bool AllowBackdatedLeave { get; set; }
        public int BackdatedLimitInDays { get; set; }
        public bool AllowFutureDatedLeave { get; set; }
        public int FutureDatedLimitInDays { get; set; }
        public int MinNoticePeriodInDays { get; set; }
        public int? MaxDaysPerApplication { get; set; }
        public int? MinDaysPerApplication { get; set; }
        public bool AllowMixedLeaveTypesInSingleApplication { get; set; }
        public bool IncludeHolidaysInLeaveCount { get; set; }
        public bool IncludeWeekendsInLeaveCount { get; set; }
        public bool AllowLeaveDuringNoticePeriod { get; set; }
        public bool BlockLeaveIfAttendanceMissing { get; set; }
        public int MinServiceMonthsRequired { get; set; }

        public bool AllowHalfDayLeave { get; set; }
        public TimeSpan? HalfDayCutoffTime { get; set; }

        public int DocumentRequiredAfterDays { get; set; }
        public bool RequireDocumentForHalfDay { get; set; }
        public bool RequireDocumentForLOP { get; set; }

        public bool AutoDeductForUnapprovedAbsence { get; set; }
        public List<string> AutoDeductPriority { get; set; } = new();
        public bool AutoConvertExcessLeaveToLOP { get; set; }

        public bool CompOffEnabled { get; set; }
        public int CompOffExpiryInDays { get; set; }
        public bool AllowCompOffOnHoliday { get; set; }
        public bool AllowCompOffOnWeekend { get; set; }

        public string RulesJson { get; set; } = "{}";

        public DateTime CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
    }

}

