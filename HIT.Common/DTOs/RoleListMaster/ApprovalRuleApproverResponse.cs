using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.RoleListMaster
{
    public class ApprovalRuleApproverResponse
    {
        public int RuleId { get; set; }
        public string RequestType { get; set; }
        public List<ApproverDto> Approvers { get; set; } = new();
    }

    public class ApproverDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int SequenceOrder { get; set; }
    }
}
