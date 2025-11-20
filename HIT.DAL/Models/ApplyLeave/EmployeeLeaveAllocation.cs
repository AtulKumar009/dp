using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApplyLeave
{
    public class EmployeeLeaveAllocation
    {
        [Key]
        public int AllocationId { get; set; }

        public int EmployeeId { get; set; }             // Link to employee
        public int LeaveTypeId { get; set; }            // Link to LeaveTypeMaster
        public int CompanyId { get; set; }

        public int TotalLeavesAllocated { get; set; }  // How many leaves allocated per year
        public int LeavesTaken { get; set; }           // Auto-calculated from EmployeeLeaveMaster
        public int LeavesRemaining { get; set; }       // Total - Taken, can be auto-calculated

        public int Year { get; set; }                   // Year for which allocation is valid
        public bool IsActive { get; set; }             // If allocation is currently valid

        public DateTime CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
