using HIT.DAL.Models.Policy.AttendancePolicyMaster;
using System;
using System.Collections.Generic;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class AttendancePolicyRequest
    {
        public string PolicyName { get; set; }
        public string Description { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime EffectiveTo { get; set; }
        public bool IsActive { get; set; }

        // Mappings
        public List<int> ShiftIds { get; set; } = new();
        public decimal FullDayHours { get; set; } = 8; // default 8
        public decimal HalfDayHours { get; set; } = 4; // default 4

        public List<int> WorkTypeIds { get; set; } = new();
        public List<int> DepartmentIds { get; set; } = new();
        public List<int> LocationIds { get; set; } = new();
        public List<int> LatePolicyIds { get; set; } = new();
        public List<int> OTPolicyIds { get; set; } = new();
        public List<int> OTRateSlabIds { get; set; } = new();
        public List<int> BonusPolicyIds { get; set; } = new();
        public List<int> SpecialAllowancePolicyIds { get; set; } = new();
        public List<int> HolidayListIds { get; set; } = new();
        public List<int> LeaveTypeIds { get; set; } = new();
        public List<int> ComplianceIds { get; set; } = new();
        public List<int> ComplianceRuleIds { get; set; } = new();

        public List<int> WeekendPolicyIds { get; set; } = new();
        public List<int> WeekendPolicyMappingIds { get; set; } = new();
      //  public List<int> WorkLocationPolicyIds { get; set; } = new();
      //  public List<int> GatePassPolicyIds { get; set; } = new();
      //  public List<int> CompOffRuleIds { get; set; } = new();
       // public List<int> PolicyRuleMappingIds { get; set; } = new();
       // public List<int> EmployeePolicyMappingIds { get; set; } = new();

        // Configs
        public AttendanceInputConfig AttendanceInputConfig { get; set; } = new();
        public EscalationConfig EscalationConfig { get; set; } = new();
        public SalaryIntegrationConfig SalaryIntegration { get; set; } = new();
        public ExceptionHandlingConfig ExceptionHandling { get; set; } = new();

        public string AdditionalMetadataJson { get; set; } = "{}";
       
    }
}
