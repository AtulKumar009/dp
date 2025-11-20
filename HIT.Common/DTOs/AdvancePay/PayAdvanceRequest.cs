using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AdvancePay
{
    public class PayAdvanceRequest
    {
        public int AdvancePaymentId { get; set; }
        public decimal PaymentAmount { get; set; }
        public string? Comments { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}
