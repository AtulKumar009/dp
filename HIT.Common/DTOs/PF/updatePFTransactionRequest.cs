using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class UpdatePFTransactionRequest
    {
        public int PFTransactionId { get; set; } // required

        // Editable by user / HR / Admin
        public decimal? WageConsidered { get; set; } // optional override
        public decimal? EmployeeContribution { get; set; } // optional override
        public decimal? EmployerContribution { get; set; } // optional override
        public string FormulaUsed { get; set; } // optional description

        // Workflow
        public int? TransactionStatusId { get; set; } // optional update
        public DateTime? ProcessedAt { get; set; } // optional, usually auto-set when status = Approved
    }
}
