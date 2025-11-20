using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AdvancePay
{
    public class InstallmentPaymentDetail
    {
        public int InstallmentId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal PaidAmount { get; set; }
        public DateTime PaidDate { get; set; }
        public string Status { get; set; }
    }
}
