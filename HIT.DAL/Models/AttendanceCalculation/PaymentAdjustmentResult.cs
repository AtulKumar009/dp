using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.AttendanceCalculation
{
    public class PaymentAdjustment
    {
        public int PaymentAdjustmentId { get; set; }
        public string PaymentType { get; set; }          // Bonus, SpecialAllowance, Custom
        public decimal Amount { get; set; }
        public bool IsTaxable { get; set; }
        public string? DeductionType { get; set; }       // % or Fixed
        public string? AppliedFormula { get; set; }
        public string? Remarks { get; set; }
    }
}
