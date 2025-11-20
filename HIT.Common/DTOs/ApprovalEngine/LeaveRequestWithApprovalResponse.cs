using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class LeaveRequestWithApprovalResponse
    {
       
            public int GenericRequestId { get; set; }
            public int ApprovalId { get; set; }
            public string LeaveName { get; set; }
            public string RequestTypeName { get; set; }
        public int statusId { get; set; }
            public string Reason { get; set; }
            public string EmployeeName { get; set; }
            public string WorkEmail { get; set; }
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public int ApprovalStatusId { get; set; }
            public string? Comments { get; set; }
            public DateTime CreatedOn { get; set; }

            // Approver Info
            public string ApproverName { get; set; }
            public string ApproverEmail { get; set; }
        }
}
