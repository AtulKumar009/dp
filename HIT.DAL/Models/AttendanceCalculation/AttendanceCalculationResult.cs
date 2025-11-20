using System;
using System.Collections.Generic;

namespace HIT.DAL.Models.AttendanceCalculation
{
    public class AttendanceCalculationResult
    {
        public int AttendanceCalculationResultID { get; set; }

        // Context info
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Aggregates
        public double TotalHoursWorked { get; set; }
        public double TotalWorkedHoursAdjusted { get; set; }
        public double TotalDeductionAmount { get; set; }
        public int TotalLateMinutes { get; set; }
        public int TotalEarlyLeaveMinutes { get; set; }
        public int TotalOTMinutes { get; set; }

        // Status flags
        public bool IsHalfDay { get; set; }
        public bool IsAbsent { get; set; }

        // Audit
        public int ProcessedBy { get; set; }
        public DateTime ProcessedOn { get; set; }

        // Details
        public List<AttendanceCalculationPerDay> PerDayDetails { get; set; } = new();
        public AttendanceRecord Record { get; set; }
        public List<PaymentAdjustment> PaymentAdjustments { get; set; } = new();
        public List<LeaveAdjustment> LeaveAdjustments { get; set; } = new();
    }
}
