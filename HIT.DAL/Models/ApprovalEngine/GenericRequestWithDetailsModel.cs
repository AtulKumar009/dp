using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApprovalEngine
{
    public class GenericRequestWithDetailsModel
    {
        // GenericRequestMaster fields
        public int GenericRequestId { get; set; }
        public int RequestTypeId { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsActive { get; set; }

        // RequestTypeMaster fields
        public string RequestTypeName { get; set; }
        public string? RequestTypeCode { get; set; }

        // ApprovalMaster fields (nullable - may not have approval yet)
        public int? ApprovalId { get; set; }
        public int? ApproverId { get; set; }
        public string? ApprovalComments { get; set; }
        public DateTime? ApprovalCreatedOn { get; set; }
    }
}
