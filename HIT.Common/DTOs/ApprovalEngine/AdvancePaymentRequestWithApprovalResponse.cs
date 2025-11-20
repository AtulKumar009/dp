using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class AdvancePaymentRequestWithApprovalResponse
    {
        public int GenericRequestId { get; set; }
        public int ApprovalId { get; set; }
        public string RequestTypeName { get; set; }
        public int StatusId { get; set; }
        public string Reason { get; set; }

        // Employee
        public string EmployeeName { get; set; }
        public string WorkEmail { get; set; }

        // Advance Payment Details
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

        // Approval Info
        public int ApprovalStatusId { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedOn { get; set; }

        // Approver Info
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
    }
}
