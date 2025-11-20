using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeLeave
{
    public class EmployeeLeaveResponse
    {
        public int ApplyLeaveId { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveName { get; set; }
        public string LeaveCode { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<int> ApprovedBy { get; set; } = new List<int>();

        public string Reason { get; set; }
        public int Status { get; set; }
        public int SubmittedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
