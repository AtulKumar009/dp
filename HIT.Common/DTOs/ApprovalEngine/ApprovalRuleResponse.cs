using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class ApprovalRuleResponse
    {

        public int RuleId { get; set; }
        public string RequestType { get; set; } // e.g. Leave, Expense, Laptop
        public bool AllowCustomApprover { get; set; }
        public int CompanyId { get; set; } // FK → Company Master (if any)

    }
}

