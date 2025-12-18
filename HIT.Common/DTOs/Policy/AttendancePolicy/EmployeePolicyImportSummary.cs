using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.AttendancePolicy
{
    public class EmployeePolicyImportSummary
    {
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
