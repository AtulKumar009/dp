using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeLeave
{
    public class EmployeeLeaveAllocationUpdateRequest
    {
        [Required]
        public int AllocationId { get; set; } // Must exist for update

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public int LeaveTypeId { get; set; }


        [Required]
        public int TotalLeavesAllocated { get; set; }

        public int LeavesTaken { get; set; }

        public int LeavesRemaining { get; set; }

        [Required]
        public int Year { get; set; }

        public bool IsActive { get; set; }

    }
}
