using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class AttendanceResult
    {
        public bool IsLate { get; set; }
        public bool IsHalfDay { get; set; }
        public bool IsLeaveConverted { get; set; }
        public bool IsOvertimeApplicable { get; set; }
        public TimeSpan OvertimeDuration { get; set; }
        public bool IsPresent { get; set; }
        public int LateMarks { get; set; }
        public double Overtime { get; set; }
        public string Remark { get; set; }

        public string Status { get; set; }
    }
}
