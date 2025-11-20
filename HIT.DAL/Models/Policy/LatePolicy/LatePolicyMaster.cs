using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HIT.DAL.Models.Base;
using HIT.DAL.Models.Policy.Work_Type;
using HIT.DAL.Models.ShiftModles;

namespace HIT.DAL.Models.Policy.Attendance
{
    public class LatePolicyMaster 
    {
        [Key]
        public int LatePolicyId { get; set; }             // Primary Key

        [Required, MaxLength(150)]
        public string PolicyName { get; set; }            // Unique name/identifier
        public string? Description { get; set; }          // HR-friendly description

        // 📅 Validity
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;

        // 🎯 Core Late Policy Rules
        public int GraceMinutesPerDay { get; set; }       // Daily grace minutes
        public int MaxGraceOccurrences { get; set; }      // Allowed grace in a month
        public int LateThresholdMinutes { get; set; }     // After this → strict penalty
        public int MaxLateAllowedPerMonth { get; set; }   // Max late entries/month

        // ⚖️ Penalty Mechanisms
        public bool DeductHalfDay { get; set; }
        public bool DeductFullDay { get; set; }
        public decimal? DeductionAmount { get; set; }
        public string? DeductionType { get; set; }        // (Fixed / % of Salary / Leave Adjustment)

        // 🌿 Leave & Comp Off Handling
        public bool AutoAdjustWithLeave { get; set; }
        public bool AllowCompOffAdjustment { get; set; }
        public string? LeaveAdjustmentPriority { get; set; } // (CL > EL > LOP)

        // 📢 Escalation Rules
        public int? EscalationLevel { get; set; }
        public bool NotifyManager { get; set; }
        public bool NotifyHR { get; set; }
        public bool NotifyPayroll { get; set; }

        // 🌀 Flexibility Rules
        public bool AllowWorkFromHomeAdjustment { get; set; }
        public bool AllowShiftSwap { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CompanyId { get; set; }

        // 🔗 Relations (Mapping Tables)
        public ICollection<LatePolicyWorkType> WorkTypes { get; set; } = new List<LatePolicyWorkType>();
        public ICollection<LatePolicyShift> Shifts { get; set; } = new List<LatePolicyShift>();
        public ICollection<LatePolicyDepartment> Departments { get; set; } = new List<LatePolicyDepartment>();
        public ICollection<LatePolicyLocation> Locations { get; set; } = new List<LatePolicyLocation>();
    }

    // 🔗 Mapping Tables
    public class LatePolicyWorkType
    {
        public int LatePolicyId { get; set; }
        public LatePolicyMaster LatePolicy { get; set; }

        public int WorkTypeId { get; set; }
        public WorkTypeMaster WorkType { get; set; }
    }

    public class LatePolicyShift
    {
        public int LatePolicyId { get; set; }
        public LatePolicyMaster LatePolicy { get; set; }

        // ✅ Matches DB: Shifts(Id)
        public int ShiftId { get; set; }
        public Shift Shift { get; set; }
    }

    public class LatePolicyDepartment
    {
        public int LatePolicyId { get; set; }
        public LatePolicyMaster LatePolicy { get; set; }

        // ✅ Matches DB: Departments(Id)
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
    }

    public class LatePolicyLocation
    {
        public int LatePolicyId { get; set; }
        public LatePolicyMaster LatePolicy { get; set; }

        // ✅ Matches DB: WorkLocations(Id)
        public int WorkLocationId { get; set; }
        public WorkLocation WorkLocation { get; set; }
    }
}
