using HIT.Common.DTOs.AttendanceCalculation;
using HIT.DAL.Models.AttendanceCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class AttendanceCalculationResponse
    {
        public int AttendanceCalculationResultID { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }

        // DTO list for response
        public List<AttendanceCalculationPerDayDto> PerDayDetails { get; set; } = new();

        public List<PaymentAdjustment> PaymentAdjustments { get; set; } = new();
        public List<LeaveAdjustment> LeaveAdjustments { get; set; } = new();
        public int TotalLateMinutes { get; set; }
        public int TotalEarlyLeaveMinutes { get; set; }
        public int TotalOTMinutes { get; set; }
        public double TotalWorkedHoursAdjusted { get; set; }
        public bool IsHalfDay { get; set; }
        public bool IsAbsent { get; set; }
    }
}
