using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.EmployeeEntity
{
    public class WeekendPolicyMaster
    {
        public int WeekendPolicyId { get; set; }
        [Required]
        public string PolicyName { get; set; }

        public bool IsFixedWeekend { get; set; }

        public bool Sunday { get; set; }
        public bool Monday { get; set; }
        public bool Tuesday { get; set; }
        public bool Wednesday { get; set; }
        public bool Thursday { get; set; }
        public bool Friday { get; set; }
        public bool Saturday { get; set; }

        public bool AlternateSaturday { get; set; }
        public bool FirstSaturdayOff { get; set; }
        public bool SecondSaturdayOff { get; set; }
        public bool ThirdSaturdayOff { get; set; }
        public bool FourthSaturdayOff { get; set; }

        public bool IsHalfDayWeekend { get; set; }
        public TimeSpan? HalfDayStartTime { get; set; }
        public TimeSpan? HalfDayEndTime { get; set; }

        public bool IsRotationalWeekend { get; set; }
        public string? RotationalRuleJson { get; set; }

        public bool AllowOverrideByShift { get; set; }

        public string? Remarks { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
    }
}
