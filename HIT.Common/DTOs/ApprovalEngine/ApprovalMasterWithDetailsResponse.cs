using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class ApprovalMasterWithDetailsResponse
    {
        public int ApprovalId { get; set; }
        public int GenericRequestId { get; set; }
        public int ApproverId { get; set; }
        public int StatusId { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }
        public int CompanyId { get; set; }

        // Request details
        public int RequestTypeId { get; set; }
        public int RequestedByEmployeeId { get; set; }
        public string RequestTypeName { get; set; }
        public string? RequestTypeCode { get; set; }
    }
}
