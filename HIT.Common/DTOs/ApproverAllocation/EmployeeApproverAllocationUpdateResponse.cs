using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApproverAllocation
{
    public class EmployeeApproverAllocationUpdateResponse
    {
        public int AllocationId { get; set; }
        public int EmployeeId { get; set; }
        public int ApproverId { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
