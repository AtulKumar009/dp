using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApproverAllocation
{
    public class EmployeeApproverAllocationResponse
    {
        public int AllocationId { get; set; }
        public int EmployeeId { get; set; }
        public int ApproverId { get; set; }
        public int CompanyId { get; set; }
        public bool IsActive { get; set; }

       public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
