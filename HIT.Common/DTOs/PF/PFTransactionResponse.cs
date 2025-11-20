using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PF
{
    public class PFTransactionResponse
    {
        public int PFTransactionId { get; set; }                     // PK (auto-increment)

        // References
        public int EmployeeId { get; set; }             // FK -> Employee
        public int CompanyId { get; set; }              // FK -> Company
        public int PFSettingsId { get; set; }           // FK -> PFSettings (rule used at run)
        public int? PFEmployeeMappingId { get; set; }   // FK -> PFEmployeeMapping (if override applied)

        // Payroll Context
        public DateTime PayrollMonth { get; set; }      // Store as YYYY-MM-01 (first day of month)

        // Calculated Snapshot
        public decimal WageConsidered { get; set; }     // Wage used for PF calculation
        public decimal EmployeeContribution { get; set; }   // Deducted from employee
        public decimal EmployerContribution { get; set; }   // Paid by employer
        public decimal TotalContribution { get; set; }      // Sum of both

        // Audit / Formula Trace
        public string FormulaUsed { get; set; }         // JSON snapshot of applied formula/config
        public List<string> AppliesOnComponents { get; set; } = new List<string>();


        // Workflow Status
        public int TransactionStatusId { get; set; }   // pending, processed, failed
        public DateTime? ProcessedAt { get; set; }      // Set only when processed

        // Metadata
        public DateTime CreatedAt { get; set; }         // Record creation timestamp
        public int CreatedBy { get; set; }


        public List<ContributionByAccountDto> ContributionsByAccount { get; set; } = new();

    }
}
