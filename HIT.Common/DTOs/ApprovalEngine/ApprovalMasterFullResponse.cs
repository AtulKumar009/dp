using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class ApprovalMasterFullResponse
    {
        // 🔹 From ApprovalMaster
        public int ApprovalId { get; set; }
        public int GenericRequestId { get; set; }
        public int ApproverId { get; set; }
        public int StatusId { get; set; }
        public int CompanyId { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }

        // 🔹 From RequestTypeMaster
        public int RequestTypeId { get; set; }
        public string RequestTypeName { get; set; }
        public string RequestTypeCode { get; set; }

        // 🔹 From GenericRequestMaster
        public int? ReferenceId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime RequestCreatedOn { get; set; }
        public DateTime? RequestUpdatedOn { get; set; }
        public bool RequestIsActive { get; set; }
    }
}
