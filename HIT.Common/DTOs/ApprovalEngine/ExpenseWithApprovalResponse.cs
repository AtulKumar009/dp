using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.ApprovalEngine
{
    public class ExpenseWithApprovalResponse
    {
        public int GenericRequestId { get; set; }
        public int ApprovalId { get; set; }
        public string ExpenseDetailsName { get; set; }
        public DateTime ExpenseDate { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string FileName { get; set; }
        public int StatusId { get; set; }
        public string EmployeeName { get; set; }
        public string WorkEmail { get; set; }
        public int ApprovalStatusId { get; set; }
        public string ApproverName { get; set; }
        public string ApproverEmail { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
