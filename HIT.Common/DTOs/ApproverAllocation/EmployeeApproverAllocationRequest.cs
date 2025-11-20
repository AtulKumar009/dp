using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApproverAllocation
{
    public class EmployeeApproverAllocationRequest
    {
        public int EmployeeId { get; set; }
        public int ApproverId { get; set; }
    }
}
