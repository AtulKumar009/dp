using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class EmployeeAttendancePolicyImportRequest
    {
        public string EmployeeCode { get; set; }           // DG001
        public string EmployeeName { get; set; }           // Raj Kumar
        public string AttendancePolicyName { get; set; }   // Shift Policy A
        public DateTime EffectiveFrom { get; set; }
        public DateTime EffectiveTo { get; set; }
    }
}
