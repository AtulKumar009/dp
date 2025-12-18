using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Work_Type
{
    public class EmploymentTypeMasterResponse
    {
        public int EmploymentTypeId { get; set; }   // PK
        public string EmploymentTypeName { get; set; } = string.Empty;  // e.g., Full-Time, Part-Time
        public string? Description { get; set; }    // optional description
        public bool IsActive { get; set; } = true;  // status
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public int CompanyId { get; set; }
 
    }
}
