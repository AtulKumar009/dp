using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApprovalEngine
{
    public class OnDutyRequestWithApprovalModel
    {
        public int GenericRequestId { get; set; }
        public int RequestTypeId { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        // OnDuty-specific fields
        public int OnDutyId { get; set; }
        public string Purpose { get; set; }
        public string Location { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Remarks { get; set; }

        // Approval info
        public int ApprovalId { get; set; }
        public int ApproverId { get; set; }
        public string? Comments { get; set; }
        public int ApprovalStatusId { get; set; }
        public DateTime ApprovalCreatedOn { get; set; }
        public DateTime? ApprovalUpdatedOn { get; set; }

        // Request Type info
        public string RequestTypeName { get; set; }
        public string RequestTypeCode { get; set; }

        // Employee Info
        public string EmployeeName { get; set; }
        public string WorkEmail { get; set; }

        // Approver Info
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
    }
}
