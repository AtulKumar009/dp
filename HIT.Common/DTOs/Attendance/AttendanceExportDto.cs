using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class AttendanceExportDto
    {
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public TimeSpan? InTime { get; set; }
        public TimeSpan? OutTime { get; set; }
        public double? TotalHours { get; set; }
        public string Status { get; set; }
        public string WorkType { get; set; }
        public string PunchType { get; set; }
        public string Shift { get; set; }
    }
}
