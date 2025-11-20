using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Subscription.ModuelModel
{
    public class ModuleSoftwareRequest
    {
        public string ModuleName { get; set; } = string.Empty; // e.g., HRMS, Docs, Payroll
        public string Description { get; set; } = string.Empty;
        public bool? IsActive { get; set; } = true;
    }
}
