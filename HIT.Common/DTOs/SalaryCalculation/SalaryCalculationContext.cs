using HIT.Common.DTOs.AttendanceCalculation;
using HIT.Common.DTOs.Auth;
using HIT.Common.DTOs.Employee;
using HIT.Common.DTOs.PaySchedule;
using HIT.DAL.Models;
using HIT.DAL.Models.DbRaw;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryCalculation
{
    public class SalaryCalculationContext
    {
        public EmployeeResponse Employee { get; set; }
        public EmployeeSalaryResponse Salary { get; set; }
        public List<AttendanceRecordResponse> Attendance { get; set; }
        public PayScheduleResponse PaySchedule { get; set; }

        public int TotalWorkingDays { get; set; }
        public double DaysPresent { get; set; }
        public int AbsentDays { get; set; }
        public decimal AttendanceDeductions { get; set; }

        public decimal OvertimeHours { get; set; }
        public decimal OvertimeAmount { get; set; }

        public decimal LoanRepayment { get; set; }
    }
}
