using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Leave_Policy
{
    public class LeaveAccrualPolicy
    {
        [Key] public int AccrualPolicyId { get; set; }
        [Required] public int CompanyId { get; set; }
        [Required] public int LeaveTypeId { get; set; }                 // FK to LeaveTypeMaster
        public string PolicyCode { get; set; } = string.Empty;         // e.g. "MONTHLY_1_PER_MONTH"
        public AccrualFrequency Frequency { get; set; } = AccrualFrequency.Monthly;
        public decimal AccrualValue { get; set; } = 0m;                // units per frequency (days)
        public bool ProrateOnJoin { get; set; } = true;
        public bool ProrateOnLeave { get; set; } = false;
        public int AccrualStartsAfterServiceMonths { get; set; } = 0;  // e.g. EL starts after 6 months
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        [Column(TypeName = "nvarchar(max)")] public string ExtraJson { get; set; } = "{}"; // for complex formulas
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }

    public enum AccrualFrequency { Daily = 0, Weekly = 1, Monthly = 2, Quarterly = 3, Yearly = 4, Prorated = 5 }
}
