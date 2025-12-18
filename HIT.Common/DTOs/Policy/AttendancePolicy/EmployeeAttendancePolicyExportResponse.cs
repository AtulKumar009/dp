using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class EmployeeAttendancePolicyExportResponse
    {
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string AttendancePolicyName { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime EffectiveTo { get; set; }
    }
}
