using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF.ContributionRule
{
    public class ContributionRuleUpdateResponse
    {
        public int ContributionRuleId { get; set; }
        public string ComponentName { get; set; } = default!;
        public string Code { get; set; } = default!;
        public string AccountType { get; set; } = default!;
        public decimal Percentage { get; set; }
        public bool IsEmployerShare { get; set; }
        public string CalculationType { get; set; } = default!;
        public int? DependsOnRuleId { get; set; }
        public bool HasCeiling { get; set; }
        public decimal? CeilingAmount { get; set; }
        public decimal? MaxContribution { get; set; }
        public int? CompanyId { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }
    }
}
