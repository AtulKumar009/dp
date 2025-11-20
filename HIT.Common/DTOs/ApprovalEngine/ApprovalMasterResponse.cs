using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class ApprovalMasterResponse
    {
        public int ApprovalId { get; set; }              // PK
        public int GenericRequestId { get; set; }               // FK → GenericRequestMaster
        public int ApproverId { get; set; }             // Employee assigned to approve
        public int StatusId { get; set; }               // FK → StatusMaster (Pending/Approved/Rejected/custom)
        public int CompanyId { get; set; }             // FK → Company Master (if any)
        public string? Comments { get; set; }           // Optional notes from approver
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;  // When approval request was created
        public DateTime? UpdatedOn { get; set; }        // When approver acted
        public bool IsActive { get; set; } = true;      // Soft delete
        public int? RequestTypeId { get; set; }
        public string RequestTypeName { get; set; }
        public string RequestTypeCode { get; set; }
    }
}
