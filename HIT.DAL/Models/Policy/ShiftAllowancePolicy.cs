using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class ShiftAllowancePolicy
    {
        public int ShiftAllowancePolicyId { get; set; }
        public string PolicyName { get; set; } = string.Empty;
        public decimal AllowanceAmount { get; set; }
        public bool IsActive { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
