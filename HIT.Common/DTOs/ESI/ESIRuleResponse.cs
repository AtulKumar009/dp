using HIT.Common.Enums.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ESI
{
    public class ESIRuleResponse
    {
        public int RuleId { get; set; }
        public int CompanyId { get; set; }
        public decimal EmployeeContributionRate { get; set; }
        public decimal EmployerContributionRate { get; set; }
        public decimal WageCeiling { get; set; }
        public decimal DisabledWageCeiling { get; set; }
        public decimal DailyWageExemption { get; set; }
        public List<ESIComponent> ESIApplicableComponents { get; set; } = new();


        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    
    }
}
