using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Leave_Policy
{
    public class LeaveWorkflowPolicy
    {
        [Key] public int WorkflowPolicyId { get; set; }
        [Required] public int CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;      // e.g. "Default Multilevel"
        [Column(TypeName = "nvarchar(max)")]
        public string LevelsJson { get; set; } = "[]";        // e.g. [{level:1,roleId:5},{level:2,roleId:7}]
        public bool AutoApproveIfNoActionInDays { get; set; } = false;
        public int AutoApproveAfterDays { get; set; } = 0;
        public bool AllowCustomApproverByEmployee { get; set; } = false;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
