using System;
using System.Collections.Generic;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class EmployeePolicyMappingResponseDto
    {
        // Child collections
        public List<int> DepartmentIds { get; set; } = new();
        public List<int> LocationIds { get; set; } = new();
        public List<int> ShiftIds { get; set; } = new();
        public List<int> WorkTypeIds { get; set; } = new();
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

        // Basic mapping info
        public int MappingId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";
        public int PolicyId { get; set; }
        public string PolicyName { get; set; } = "";
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public string AdditionalMetadataJson { get; set; } = "{}";

        // Config DTOs
        public AttendanceInputConfigDto? AttendanceInputConfig { get; set; }
        public SalaryIntegrationDto? SalaryIntegration { get; set; }
        public EscalationConfigDto? EscalationConfig { get; set; }
        public ExceptionHandlingDto? ExceptionHandling { get; set; }
    }

    // Config DTOs
    public class AttendanceInputConfigDto
    {
        public bool EnableBiometric { get; set; } = true;
        public bool EnableFaceRecognition { get; set; } = true;
        public bool EnableGeoFencing { get; set; } = true;
        public bool AllowMobilePunch { get; set; } = true;
        public bool AllowManualCorrection { get; set; } = true;
        public bool ManualCorrectionApprovalRequired { get; set; } = true;
    }

    public class SalaryIntegrationDto
    {
        public bool AutoCalculateOT { get; set; } = false;
        public bool AutoCalculateLateDeduction { get; set; } = false;
        public bool AutoAdjustLeaveEncashment { get; set; } = false;
        public bool AutoApplyBonus { get; set; } = false;
        public bool AutoApplySpecialAllowance { get; set; } = false;
    }

    public class EscalationConfigDto
    {
        public int LateEscalationLevel { get; set; } = 1;
        public int AbsentEscalationLevel { get; set; } = 1;
        public int OTEscalationLevel { get; set; } = 1;
        public bool NotifyManager { get; set; } = true;
        public bool NotifyHR { get; set; } = true;
        public bool NotifyPayroll { get; set; } = true;
        public bool AutoWorkflowTrigger { get; set; } = true;
    }

    public class ExceptionHandlingDto
    {
        public bool AllowShiftSwap { get; set; } = true;
        public bool AllowWFHAdjustment { get; set; } = true;
        public bool AllowCompOffAdjustment { get; set; } = true;
        public bool ManualOverrideAllowed { get; set; } = true;
        public bool AuditRequired { get; set; } = true;
    }
}
