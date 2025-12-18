using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Leave_Policy
{
    public class EmployeeLeavePolicyAllocationRequest
    {
        public int EmployeeId { get; set; }
        public int LeavePolicyId { get; set; }

        // Optional custom period
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
    }
}
