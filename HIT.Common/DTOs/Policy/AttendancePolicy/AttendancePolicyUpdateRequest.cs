using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class AttendancePolicyUpdateRequest
    {
        public string? PolicyName { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        public decimal? FullDayHours { get; set; }
        public decimal? HalfDayHours { get; set; }

        public List<int>? ShiftIds { get; set; }
        public List<int>? WorkTypeIds { get; set; }
        public List<int>? DepartmentIds { get; set; }
        public List<int>? LocationIds { get; set; }
        public List<int>? LatePolicyIds { get; set; }
        public List<int>? OTPolicyIds { get; set; }
        public List<int>? OTRateSlabIds { get; set; }
        public List<int>? BonusPolicyIds { get; set; }
        public List<int>? SpecialAllowancePolicyIds { get; set; }
        public List<int>? HolidayListIds { get; set; }
        public List<int>? LeaveTypeIds { get; set; }
        public List<int>? ComplianceIds { get; set; }
        public List<int>? ComplianceRuleIds { get; set; }
        public List<int>? WeekendPolicyIds { get; set; }

        public AttendanceInputConfig? AttendanceInputConfig { get; set; }
        public EscalationConfig? EscalationConfig { get; set; }
        public SalaryIntegrationConfig? SalaryIntegration { get; set; }
        public ExceptionHandlingConfig? ExceptionHandling { get; set; }

        public string? AdditionalMetadataJson { get; set; }
    }

}
