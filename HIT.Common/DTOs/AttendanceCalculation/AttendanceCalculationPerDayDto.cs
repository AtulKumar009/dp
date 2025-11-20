using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AttendanceCalculation
{
    public class AttendanceCalculationPerDayDto
    {
        public DateTime Date { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public double TotalHoursWorked { get; set; }
        public int LateMinutes { get; set; }
        public int EarlyLeaveMinutes { get; set; }
        public int OTMinutes { get; set; }
        public double DeductionAmount { get; set; }
    }
}
