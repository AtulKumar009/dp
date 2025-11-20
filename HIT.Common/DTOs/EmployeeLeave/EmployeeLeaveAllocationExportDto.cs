using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeLeave
{
    public class EmployeeLeaveAllocationExportDto
    {
        public string EmployeeCode { get; set; }           // Only include fields you want
        public string EmployeeName { get; set; }       // Optional: you might map it from Employee entity
        public string LeaveType { get; set; }          // Instead of LeaveTypeId
        public int TotalLeavesAllocated { get; set; }
        public int LeavesTaken { get; set; }
        public int LeavesRemaining { get; set; }
        public int Year { get; set; }
        public bool IsActive { get; set; }
    }
}
