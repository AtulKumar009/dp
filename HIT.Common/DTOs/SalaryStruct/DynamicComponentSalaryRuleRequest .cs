using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryStruct
{
    public class DynamicComponentSalaryRuleRequest 
    {
       

        // Core behavior
        public bool? ProrateByAttendance { get; set; }
        public string? NetSalaryRoundingPolicy { get; set; }
        public int? RoundingNearestValue { get; set; }
        public bool? AllowNegativeSalary { get; set; }

        // Attendance reference
        public int? FullMonthDays { get; set; }
        public decimal? MinHoursForFullDay { get; set; }
        public decimal? MinHoursForHalfDay { get; set; }

        // Components list
        public List<SalaryComponentConfigRequest>? Components { get; set; }
    }

    public class SalaryComponentConfigRequest 
    {
        public string? ComponentName { get; set; }
        public bool? IsAttendanceSensitive { get; set; }
        public string? CalculationFormula { get; set; }
    }
}
