using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.AdvancePay
{
    public class AdvancePaymentInstallment
    {
        public int InstallmentId { get; set; }
        public int AdvancePaymentId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal InstallmentAmount { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? PaidAmount { get; set; }
        public int StatusId { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; }

        // ✅ NEW FIELD
        public string? PaymentMethod { get; set; }  // "ManualPayment" or "SalaryDeduction"
    }
    
}
