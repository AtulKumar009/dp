using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Leave_Policy
{
    public class LeavePolicyMaster
    {
        [Key] public int LeavePolicyId { get; set; }
        [Required] public int CompanyId { get; set; }

        [Required] public string PolicyName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow;
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;

        // Mappings (JSON arrays of ints or codes)
        [Column(TypeName = "nvarchar(max)")] public string ApplicableLeaveTypeIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableHolidayListIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableWeekendPolicyIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableDepartmentIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableDesignationIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableGradeIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableRoleIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableWorkLocationIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableShiftIdsJson { get; set; } = "[]";
        [Column(TypeName = "nvarchar(max)")] public string ApplicableEmploymentTypeIdsJson { get; set; } = "[]";

        // Basic rules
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

        // Half day
        public bool AllowHalfDayLeave { get; set; } = true;
        public TimeSpan? HalfDayCutoffTime { get; set; } = null;

        // Documents
        public int DocumentRequiredAfterDays { get; set; } = 3;
        public bool RequireDocumentForHalfDay { get; set; } = false;
        public bool RequireDocumentForLOP { get; set; } = false;

        // Auto deduction
        public bool AutoDeductForUnapprovedAbsence { get; set; } = true;
        [Column(TypeName = "nvarchar(max)")] public string AutoDeductPriorityJson { get; set; } = "[]"; // e.g. ["CL","SL","EL","LOP"]
        public bool AutoConvertExcessLeaveToLOP { get; set; } = true;

        // Comp-off
        public bool CompOffEnabled { get; set; } = true;
        public int CompOffExpiryInDays { get; set; } = 180;
        public bool AllowCompOffOnHoliday { get; set; } = false;
        public bool AllowCompOffOnWeekend { get; set; } = false;

        // Advanced engine and meta
        [Column(TypeName = "nvarchar(max)")] public string RulesJson { get; set; } = "{}";

        // Audit
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
