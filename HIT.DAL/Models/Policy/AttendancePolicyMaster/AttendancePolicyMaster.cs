using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.AttendancePolicyMaster
{
    public class AttendancePolicyMaster
    {
        public int AttendancePolicyId { get; set; } // PK
        public string PolicyName { get; set; }
        public string Description { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime EffectiveTo { get; set; }
        public bool IsActive { get; set; }

        // Links to other masters
        public List<int> ShiftIds { get; set; } = new();
        public List<int> WorkTypeIds { get; set; } = new();
        public List<int> DepartmentIds { get; set; } = new();
        public List<int> LocationIds { get; set; } = new();
        // New: Full day / half day config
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

        public List<int> WeekendPolicyIds { get; set; } = new();
        public List<int> WeekendPolicyMappingIds { get; set; } = new();

       // public List<int> GatePassPolicyIds { get; set; } = new();
       // public List<int> CompOffRuleIds { get; set; } = new();

        // Configs
        public AttendanceInputConfig AttendanceInputConfig { get; set; } = new();
        public EscalationConfig EscalationConfig { get; set; } = new();
        public SalaryIntegrationConfig SalaryIntegration { get; set; } = new();
        public ExceptionHandlingConfig ExceptionHandling { get; set; } = new();

        public List<int> PolicyRuleMappingIds { get; set; } = new();
        public List<int> EmployeePolicyMappingIds { get; set; } = new();

        public string AdditionalMetadataJson { get; set; } = "{}";

        // Audit
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }

        public int CompanyId { get; set; }
    }

    public class AttendanceInputConfig
    {
        public bool AllowWFHAdjustment;

        public bool EnableBiometric { get; set; }
        public bool EnableFaceRecognition { get; set; }
        public bool EnableGeoFencing { get; set; }
        public bool AllowMobilePunch { get; set; }
        public bool AllowManualCorrection { get; set; }
        public bool ManualCorrectionApprovalRequired { get; set; }
    }

    public class EscalationConfig
    {
        public int LateEscalationLevel { get; set; }
        public int AbsentEscalationLevel { get; set; }
        public int OTEscalationLevel { get; set; }
        public bool NotifyManager { get; set; }
        public bool NotifyHR { get; set; }
        public bool NotifyPayroll { get; set; }
        public bool AutoWorkflowTrigger { get; set; }
    }

    public class SalaryIntegrationConfig
    {
        public bool AutoCalculateOT { get; set; }
        public bool AutoCalculateLateDeduction { get; set; }
        public bool AutoAdjustLeaveEncashment { get; set; }
        public bool AutoApplyBonus { get; set; }
        public bool AutoApplySpecialAllowance { get; set; }
    }

    public class ExceptionHandlingConfig
    {
        public bool AllowShiftSwap { get; set; }
        public bool AllowWFHAdjustment { get; set; }
        public bool AllowCompOffAdjustment { get; set; }
        public bool ManualOverrideAllowed { get; set; }
        public bool AuditRequired { get; set; }
    }
}
