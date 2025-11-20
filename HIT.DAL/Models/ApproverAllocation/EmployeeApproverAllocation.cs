using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApproverAllocation
{
    public class EmployeeApproverAllocation : AuditInfo
    {
        public int AllocationId { get; set; }

        public int EmployeeId { get; set; }
        public int ApproverId { get; set; }
        public int CompanyId { get; set; }

        public bool IsActive { get; set; } = true;

       
    }
}
