using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ESI
{
    public class ESIRuleMaster
    {
        public int RuleId { get; set; }
        public int CompanyId { get; set; } // FK -> CompanyMaster

        public decimal EmployeeContributionRate { get; set; } // e.g. 0.75
        public decimal EmployerContributionRate { get; set; } // e.g. 3.25
        public decimal WageCeiling { get; set; } // e.g. 21000
        public decimal DisabledWageCeiling { get; set; } // e.g. 25000
        public decimal DailyWageExemption { get; set; } // e.g. 176

        public string? ESIApplicableComponents { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
        // Audit fields
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

     
    }
}
