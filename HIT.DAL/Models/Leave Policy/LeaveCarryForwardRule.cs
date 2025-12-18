using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Leave_Policy
{
    public class LeaveCarryForwardRule
    {
        [Key] public int CarryForwardRuleId { get; set; }
        [Required] public int CompanyId { get; set; }
        [Required] public int LeaveTypeId { get; set; }
        public bool AllowCarryForward { get; set; } = false;
        public int MaxCarryForwardDays { get; set; } = 0;
        public int CarryForwardExpiryInMonths { get; set; } = 12;
        public bool CarryForwardProrated { get; set; } = false;
        // Conditions JSON: e.g. { "excludeIfInNoticePeriod": true, "minBalance": 5 }
        [Column(TypeName = "nvarchar(max)")] public string ConditionsJson { get; set; } = "{}";
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
