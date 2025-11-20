using HIT.Common.DTOs.AttendanceCalculation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class OTCalculationDataDto
    {
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public double? TotalHoursWorked { get; set; }

        public List<ShiftSegmentDto> ShiftSegments { get; set; } = new();
        public int TotalOTMinutes { get; set; }
        public decimal OTAmount { get; set; }
    }
}
