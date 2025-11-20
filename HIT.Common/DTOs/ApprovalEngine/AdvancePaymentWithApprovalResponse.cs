using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class AdvancePaymentWithApprovalResponse
    {
        public int GenericRequestId { get; set; }
        public int ApprovalId { get; set; }
        public decimal AdvancePaymentAmount { get; set; }
        public string AdvancePaymentType { get; set; }
        public int NoOfInstallments { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime RepaymentStartDate { get; set; }
        public string RepaymentMode { get; set; }
        public int StatusId { get; set; }
        public string EmployeeName { get; set; }
        public string WorkEmail { get; set; }
        public string Reason { get; set; }
        public string Comments { get; set; }
        public int ApprovalStatusId { get; set; }
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
