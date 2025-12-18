using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Leave_Policy
{
    public class EmployeeLeavePolicyAllocationResponse
    {
        public int AllocationId { get; set; }

        public int EmployeeId { get; set; }
        public int LeavePolicyId { get; set; }

        public DateTime AllocatedOn { get; set; }

        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public int CompanyId { get; set; }
        public bool IsActive { get; set; }

        // Audit info
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
