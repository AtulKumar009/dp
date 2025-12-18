using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class MonthlyAttendanceSummaryExcelDto
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }

        public int TotalMonthDays { get; set; }
        public int PresentDays { get; set; }
        public int LeaveDays { get; set; }
        public int AbsentDays { get; set; }
        public double OTHours { get; set; }
        public int Month { get; set; }  
        public int Year { get; set; }   
    }
}
