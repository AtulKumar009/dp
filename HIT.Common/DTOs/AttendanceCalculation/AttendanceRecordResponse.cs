using System;
using System.Collections.Generic;

namespace HIT.Common.DTOs.AttendanceCalculation
{
    public class AttendanceRecordResponse
    {
        

        // ⚡ Identification
        public int AttendanceRecordId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public int CompanyId { get; set; }
        public int DepartmentId { get; set; }

        // ⏱ Raw Attendance
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public double? TotalHoursWorked { get; set; }

        // 🕒 Shift Segments
        public List<ShiftSegmentDto> ShiftSegments { get; set; } = new();

        // 🚦 Attendance Calculations
       
       
        public double? DeductionAmount { get; set; }
        public bool IsDeductedHalfDay { get; set; }
        public bool IsDeductedFullDay { get; set; }
        public string? InPunchType { get; set; }
        public string? OutPunchType { get; set; }

        // 🏖 Holiday & Leave
        public bool IsWeekend { get; set; }
        public bool IsHoliday { get; set; }
        public int? HolidayId { get; set; }
       

        // 🔧 Metadata / Audit
        public string? Remarks { get; set; }
        public DateTime ProcessedOn { get; set; }
        public int ProcessedBy { get; set; }
       
        public int AppliedPolicyId { get; set; }
        public string? AppliedPolicyName { get; set; }
    }

    // Shift segment DTO
    public class ShiftSegmentDto
    {
        public int? ShiftId { get; set; }
        public TimeSpan? ShiftStart { get; set; }
        public TimeSpan? ShiftEnd { get; set; }
        public TimeSpan? CoreStart { get; set; }
        public TimeSpan? CoreEnd { get; set; }
        public int LateMinutes { get; set; }
        public int EarlyLeaveMinutes { get; set; }
        public int? OTMinutes { get; set; }
        public bool CoreHoursViolated { get; set; }
    }

    // Payment adjustment DTO
   
}
