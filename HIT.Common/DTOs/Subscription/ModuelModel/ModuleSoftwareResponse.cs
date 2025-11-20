using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Subscription.ModuelModel
{
    public class ModuleSoftwareResponse
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty; // e.g., HRMS, Docs, Payroll
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int? CompanyId { get; set; } // For custom modules
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
