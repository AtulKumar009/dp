using HIT.Common.Enums.ESI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ESI
{
    public class ESIRuleRequest
    {
        public decimal EmployeeContributionRate { get; set; }
        public decimal EmployerContributionRate { get; set; }
        public decimal WageCeiling { get; set; }
        public decimal DisabledWageCeiling { get; set; }
        public decimal DailyWageExemption { get; set; }
        public ESIComponent ESIApplicableComponents { get; set; } // User selects from enum

        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
    }
}
