using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeLeave
{
    public class EmployeeLeaveAllocationResponse
    {
        public int AllocationId { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public int CompanyId { get; set; }
        public int TotalLeavesAllocated { get; set; }
        public int LeavesTaken { get; set; }
        public int LeavesRemaining { get; set; }
        public int Year { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
