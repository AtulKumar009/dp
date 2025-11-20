using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeLeave
{
    public class EmployeeLeaveAllocationImportDto
    {
        public string EmployeeCode { get; set; }  // from Excel
        public string LeaveType { get; set; } // from Excel
        public int TotalLeavesAllocated { get; set; }
        public int LeavesTaken { get; set; } = 0;
        public int LeavesRemaining { get; set; } = 0;
        public int Year { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
