using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class AttendancePolicyResponse
    {
        public int AttendancePolicyId { get; set; }
        public string PolicyName { get; set; }
        public string Description { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime EffectiveTo { get; set; }
        public bool IsActive { get; set; }

        public List<int> ShiftIds { get; set; } = new();
        public List<int> WorkTypeIds { get; set; } = new();
        public List<int> DepartmentIds { get; set; } = new();
        public List<int> LocationIds { get; set; } = new();
        public decimal FullDayHours { get; set; } = 8; // default 8
        public decimal HalfDayHours { get; set; } = 4; // default 4


        public List<int> LatePolicyIds { get; set; } = new();
        public List<int> OTPolicyIds { get; set; } = new();
        public List<int> OTRateSlabIds { get; set; } = new();
        public List<int> BonusPolicyIds { get; set; } = new();
        public List<int> SpecialAllowancePolicyIds { get; set; } = new();

        public List<int> HolidayListIds { get; set; } = new();
        public List<int> LeaveTypeIds { get; set; } = new();
        public List<int> ComplianceIds { get; set; } = new();
        public List<int> ComplianceRuleIds { get; set; } = new();

        public AttendanceInputConfig AttendanceInputConfig { get; set; } = new();
        public AttendancePolicyExtendedRules ExtendedRules { get; set; } = new(); // ✅ NEW

        public EscalationConfig EscalationConfig { get; set; } = new();
        public SalaryIntegrationConfig SalaryIntegration { get; set; } = new();
        public ExceptionHandlingConfig ExceptionHandling { get; set; } = new();

        public string AdditionalMetadataJson { get; set; } = "{}";
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int CompanyId { get; set; }
    }
}
