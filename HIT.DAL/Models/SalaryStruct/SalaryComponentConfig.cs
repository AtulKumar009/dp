using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.SalaryStruct
{
    public class SalaryComponentConfig :AuditInfo
    {
        public int? RuleId { get; set; }
        // Name from salary master
        public string? ComponentName { get; set; }

        // True = prorate using attendance
        public bool? IsAttendanceSensitive { get; set; }

        // Optional override (fixed amount)

        // Optional formula (future support)
        public string? CalculationFormula { get; set; }
    }
}
