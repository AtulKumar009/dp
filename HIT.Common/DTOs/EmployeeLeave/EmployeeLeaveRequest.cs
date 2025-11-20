using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeLeave
{
    public class EmployeeLeaveRequest
    {
       // public int ApplyLeaveId { get; set; }
        public int EmployeeId { get; set; }
      //  public int CompanyId { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveName { get; set; }
        public string LeaveCode { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; }
      
      
        public List<int>? CustomApproverIds { get; set; }
    }
}
