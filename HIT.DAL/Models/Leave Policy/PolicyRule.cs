using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Leave_Policy
{
    // Atomic rule records admins manage via UI; engine consumes these
    public class PolicyRule
    {
        [Key] public int PolicyRuleId { get; set; }
        [Required] public int CompanyId { get; set; }
        [Required] public int LeavePolicyId { get; set; }
        public string RuleCode { get; set; } = string.Empty;   // e.g., "SHORT_LEAVE_LIMIT"
        public string RuleName { get; set; } = string.Empty;
        public bool Enabled { get; set; } = true;
        public int Priority { get; set; } = 100;
        [Column(TypeName = "nvarchar(max)")] public string WhenJson { get; set; } = "{}";  // conditions
        [Column(TypeName = "nvarchar(max)")] public string ThenJson { get; set; } = "{}";  // actions
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
