using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class GenericRequestWithDetailsResponse
    {
        public int GenericRequestId { get; set; }
        public int RequestTypeId { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsActive { get; set; }

        // Request Type details
        public string RequestTypeName { get; set; }
        public string? RequestTypeCode { get; set; }

        // Approval details (if exists)
        public int? ApprovalId { get; set; }
        public int? ApproverId { get; set; }
        public string? ApprovalComments { get; set; }
        public DateTime? ApprovalCreatedOn { get; set; }
    }
}
