using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Leave_Policy
{
    public class EmployeeLeavePolicyAllocationImportDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string LeavePolicyName { get; set; } = string.Empty;
        public string EffectiveFrom { get; set; }   // <- was DateTime?
        public string EffectiveTo { get; set; }     // <- was DateTime?
        public bool IsActive { get; set; } = true;
    }
}
