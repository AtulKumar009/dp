using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class EmployeeOTPermissionRequest
    {
        public int EmployeeId { get; set; }
        public bool IsAllowed { get; set; }
        public double? MaxOTHoursPerDay { get; set; } // optional limit
    }
}
