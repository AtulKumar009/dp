using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApprovalEngine
{
    public class GenericRequestMaster
    {
        public int? ReferenceId { get; set; }

        public int GenericRequestId { get; set; }               // PK
        public int RequestTypeId { get; set; }           // FK → RequestTypeMaster
      public int EmployeeId { get; set; }              // Who applied
        public int CompanyId { get; set; }               // FK → CompanyMaster
        public int StatusId { get; set; }                // FK → StatusMaster
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedOn { get; set; }         // Last update timestamp
        public bool IsActive { get; set; } = true;      // Soft delete
    }
}
