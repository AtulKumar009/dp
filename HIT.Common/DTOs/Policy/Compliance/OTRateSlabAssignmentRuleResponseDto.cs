using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.Compliance
{
    public class OTRateSlabAssignmentRuleResponseDto
    {
        public int OTRateSlabAssignmentRuleId { get; set; }
        public string RuleCode { get; set; }
        public string EntityName { get; set; }
        public string? ConditionExpression { get; set; }
        public string ErrorMessage { get; set; }
        public bool? IsEnabled { get; set; }
       
    }
}
