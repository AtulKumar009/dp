using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.Compliance
{
    public class OTRateSlabAssignmentRule
    {
        public int OTRateSlabAssignmentRuleId { get; set; }
        public string RuleCode { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string? ConditionExpression { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public bool? IsEnabled { get; set; }
    }
}
