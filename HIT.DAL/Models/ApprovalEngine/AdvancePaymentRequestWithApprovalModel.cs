using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.ApprovalEngine
{
    public class AdvancePaymentRequestWithApprovalModel
    {
        public int GenericRequestId { get; set; }
        public int RequestTypeId { get; set; }
        public int EmployeeId { get; set; }
        public int CompanyId { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }

        // Advance Payment Specific
        public int AdvancePaymentId { get; set; }
        public decimal AdvancePaymentAmount { get; set; }
        public string AdvancePaymentType { get; set; }
        public int NoOfInstallments { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime RepaymentStartDate { get; set; }
        public DateTime? RepaymentEndDate { get; set; }
        public decimal? AmountRepaid { get; set; }
        public decimal BalanceAmount { get; set; }
        public bool IsFullyRepaid { get; set; }
        public string RepaymentMode { get; set; }
        public string? Reason { get; set; }

        // Approval Info
        public int ApprovalId { get; set; }
        public int ApproverId { get; set; }
        public int ApprovalStatusId { get; set; }
        public string? Comments { get; set; }
        public DateTime ApprovalCreatedOn { get; set; }
        public DateTime? ApprovalUpdatedOn { get; set; }

        // Request Type + Employee + Approver
        public string RequestTypeName { get; set; }
        public string RequestTypeCode { get; set; }
        public string EmployeeName { get; set; }
        public string WorkEmail { get; set; }
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
    }
}
