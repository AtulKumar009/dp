using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AdvancePay
{
    public class PaymentResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal RemainingBalance { get; set; }
        public bool IsFullyRepaid { get; set; }
        public List<InstallmentPaymentDetail> InstallmentsPaid { get; set; }
    }
}
