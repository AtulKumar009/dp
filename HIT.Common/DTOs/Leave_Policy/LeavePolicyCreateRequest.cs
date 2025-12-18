using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Leave_Policy
{
    public class LeavePolicyCreateRequest
    {
     

        public string PolicyName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;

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

        public bool AllowBackdatedLeave { get; set; } = true;
        public int BackdatedLimitInDays { get; set; } = 7;
        public bool AllowFutureDatedLeave { get; set; } = true;
        public int FutureDatedLimitInDays { get; set; } = 365;
        public int MinNoticePeriodInDays { get; set; } = 0;
        public int? MaxDaysPerApplication { get; set; }
        public int? MinDaysPerApplication { get; set; }
        public bool AllowMixedLeaveTypesInSingleApplication { get; set; } = false;
        public bool IncludeHolidaysInLeaveCount { get; set; } = false;
        public bool IncludeWeekendsInLeaveCount { get; set; } = false;
        public bool AllowLeaveDuringNoticePeriod { get; set; } = false;
        public bool BlockLeaveIfAttendanceMissing { get; set; } = false;
        public int MinServiceMonthsRequired { get; set; } = 0;

        public bool AllowHalfDayLeave { get; set; } = true;
        public TimeSpan? HalfDayCutoffTime { get; set; }

        public int DocumentRequiredAfterDays { get; set; } = 3;
        public bool RequireDocumentForHalfDay { get; set; } = false;
        public bool RequireDocumentForLOP { get; set; } = false;

        public bool AutoDeductForUnapprovedAbsence { get; set; } = true;
        public List<string> AutoDeductPriority { get; set; } = new(); // e.g. ["CL","SL","EL","LOP"]
        public bool AutoConvertExcessLeaveToLOP { get; set; } = true;

        public bool CompOffEnabled { get; set; } = true;
        public int CompOffExpiryInDays { get; set; } = 180;
        public bool AllowCompOffOnHoliday { get; set; } = false;
        public bool AllowCompOffOnWeekend { get; set; } = false;

        public string RulesJson { get; set; } = "{}";
    }

}
