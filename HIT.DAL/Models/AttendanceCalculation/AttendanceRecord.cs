using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.AttendanceCalculation
{
    public class AttendanceRecord
    {
       

        public int AttendanceRecordId { get; set; }
        public int EmployeeId { get; set; }
        public int AttendanceId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public int CompanyId { get; set; }
        public int DepartmentId { get; set; }

        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public int? ShiftId { get; set; }
        public double? TotalHoursWorked { get; set; }

        // Multi-shift segments
        public List<ShiftSegment> ShiftSegments { get; set; } = new List<ShiftSegment>();

        // Leave & holiday flags
        public bool IsWeekend { get; set; }
        public bool IsHoliday { get; set; }
        public int? HolidayId { get; set; }
        public int? LeaveTypeId { get; set; }
        public double? DeductionAmount { get; set; }
        public bool IsDeductedHalfDay { get; set; }
        public bool IsDeductedFullDay { get; set; }
        public string? InPunchType { get; set; }
        public string? OutPunchType { get; set; }
        // Audit & metadata
        public string? Remarks { get; set; }
        public DateTime ProcessedOn { get; set; }
        public int ProcessedBy { get; set; }
        public Dictionary<string, object> AdditionalMetadata { get; set; } = new();
        public int? AppliedPolicyId { get; set; }
        public string? AppliedPolicyName { get; set; }
    }
}
