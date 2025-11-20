using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.PF
{
    public class PFEmployeeMapping
    {
        public List<string>? AppliesOnComponents { get; set; } = new();

        public int PFEmployeeMappingId { get; set; }
        public int EmployeeId { get; set; }
        public string? PfNumber { get; set; }
        public bool IsOptedOut { get; set; }
        public int? PFSettingsId { get; set; }

        // Overrides
        public string? OverrideCalculationType { get; set; } // "percentage", "fixed"
        public decimal? OverridePercentage { get; set; }
        public decimal? OverrideFixedAmount { get; set; }

        // Versioning
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public int CompanyId { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
