using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApprovalEngine
{
    public class LeaveRequestWithApprovalModel
    {
        // From GenericRequestMaster
        public int GenericRequestId { get; set; }
        public int RequestTypeId { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        // From EmployeeLeaveMaster
        public int ApplyLeaveId { get; set; }
        public string LeaveName { get; set; }
        public string LeaveCode { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; }

        // From ApprovalMaster
        public int ApprovalId { get; set; }
        public int ApproverId { get; set; }
        public string? Comments { get; set; }
        public int ApprovalStatusId { get; set; }
        public DateTime ApprovalCreatedOn { get; set; }
        public DateTime? ApprovalUpdatedOn { get; set; }

        // From RequestTypeMaster
        public string RequestTypeName { get; set; }
        public string RequestTypeCode { get; set; }

        // Employee Info (who applied)
        public string EmployeeName { get; set; }
        public string WorkEmail { get; set; }

        // 🧠 Approver Info (auto-detected from Employees or Users)
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
    }
}
