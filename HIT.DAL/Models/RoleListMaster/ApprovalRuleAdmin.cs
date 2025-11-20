using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.RoleListMaster
{
    public class ApprovalRuleAdmin
    {
        public int ApprovalRuleAdminId { get; set; }
        
        public int EmployeeRoleMappingId { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int RuleId { get; set; }
        public int RuleRoleId { get; set; }
        
        public int SequenceOrder { get; set; } // 1 = first approver, 2 = next...
        public int CompanyId { get; set; } // FK → Company Master (if any)
    }
}
