using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF.ContributionRule
{
    public class ContributionRuleUpdateRequest
    {
      

        // Nullable fields mean "update only if not null"
        public string? ComponentName { get; set; }
        public string? Code { get; set; }
        public string? AccountType { get; set; }
        public decimal? Percentage { get; set; }
        public bool? IsEmployerShare { get; set; }
        public string? CalculationType { get; set; }
        public int? DependsOnRuleId { get; set; }
        public bool? HasCeiling { get; set; }
        public decimal? CeilingAmount { get; set; }
        public decimal? MaxContribution { get; set; }
        public int? CompanyId { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool? IsActive { get; set; }
    }
}
