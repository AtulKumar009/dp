using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApprovalEngine
{
    public class ApprovalRuleRole
    {
        public int RuleRoleId { get; set; }
        public int RuleId { get; set; }
        public int RoleId { get; set; } // maps to EmployeeRoleMapping.RoleId
        public int SequenceOrder { get; set; } // 1 = first approver, 2 = next...
        public int CompanyId { get; set; } // FK → Company Master (if any)
        public bool CanOverrideLowerRoles { get; set; }

        public static implicit operator int(ApprovalRuleRole v)
        {
            throw new NotImplementedException();
        }
    }
}
