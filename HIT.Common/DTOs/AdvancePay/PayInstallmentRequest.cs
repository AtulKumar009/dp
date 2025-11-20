using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AdvancePay
{
    public class PayInstallmentRequest
    {
        public int InstallmentId { get; set; }
        public decimal PaidAmount { get; set; }
        public string? Comments { get; set; }
        public DateTime? PaidDate { get; set; } // Optional, defaults to today
    }
}
