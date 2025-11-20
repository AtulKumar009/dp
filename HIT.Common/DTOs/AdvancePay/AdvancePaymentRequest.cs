using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AdvancePay
{
    public class AdvancePaymentRequest
    {
        // Core details
        public int EmployeeId { get; set; }
        public decimal AdvancePaymentAmount { get; set; }
        public string AdvancePaymentType { get; set; } = null!;

        // Repayment plan
        public int NoOfInstallments { get; set; }
        public decimal? InstallmentAmount { get; set; }
        public DateTime RepaymentStartDate { get; set; }

        // Optional approval info
        public string? Reason { get; set; }
        public string? Comments { get; set; }
        public List<int>? CustomApproverIds { get; set; } // Like leave flow
        public string RepaymentMode { get; set; } = "SalaryDeduction";  // "SalaryDeduction" or "ManualPayment"


    }

    public class AdvancePaymentInstallmentRequest
    {
        public int AdvancePaymentId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime DueDate { get; set; }
        public int StatusId { get; set; } // Pending / Paid / Overdue
        public string? Comments { get; set; }
    }
}
