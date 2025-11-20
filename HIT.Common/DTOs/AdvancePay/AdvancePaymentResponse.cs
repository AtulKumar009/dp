using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AdvancePay
{
    public class AdvancePaymentResponse
    {
        public int AdvancePaymentId { get; set; }
        public int EmployeeId { get; set; }
        public decimal AdvancePaymentAmount { get; set; }
        public string AdvancePaymentType { get; set; } = null!;
        public int NoOfInstallments { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime RepaymentStartDate { get; set; }
        public DateTime? RepaymentEndDate { get; set; }
        public decimal AmountRepaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public bool IsFullyRepaid { get; set; }

        // Status & Approval
        public int StatusId { get; set; }
        public string? Reason { get; set; }
        public string? Comments { get; set; }
        public List<int> ApprovedBy { get; set; } = new();
        public int SubmittedBy { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }

        // Include installments if you want to return them
        public List<AdvancePaymentInstallmentResponse>? Installments { get; set; }
        public string RepaymentMode { get; set; }

    }

    public class AdvancePaymentInstallmentResponse
    {
        public int InstallmentId { get; set; }
        public int AdvancePaymentId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal PaidAmount { get; set; }
        public int StatusId { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }
        public string? PaymentMethod { get; set; }

    }
}
