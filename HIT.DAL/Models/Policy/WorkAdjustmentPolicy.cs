using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class WorkAdjustmentPolicy
    {
        public int PolicyId { get; set; }
        public string PolicyType { get; set; } = string.Empty; // CompOff / WFH
        public string PolicyName { get; set; } = string.Empty;
        public bool IsEnabled { get; set; }
        public int? MaxHoursAllowed { get; set; }
        public string? Description { get; set; }

        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
