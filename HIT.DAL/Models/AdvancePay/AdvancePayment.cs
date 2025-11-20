using System;

namespace HIT.DAL.Models.AdvancePay
{
    public class AdvancePayment
    {
        public int AdvancePaymentId { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public decimal AdvancePaymentAmount { get; set; }
        public string AdvancePaymentType { get; set; }
        public int NoOfInstallments { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime RepaymentStartDate { get; set; }
        public DateTime? RepaymentEndDate { get; set; }
        public decimal? AmountRepaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public bool IsFullyRepaid { get; set; }
        public int StatusId { get; set; }
        public string? Reason { get; set; }
        public string? Comments { get; set; }
        public int SubmittedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }

        // ✅ NEW FIELD
        public string RepaymentMode { get; set; } = "SalaryDeduction";  // "SalaryDeduction" or "ManualPayment"
    }
}
