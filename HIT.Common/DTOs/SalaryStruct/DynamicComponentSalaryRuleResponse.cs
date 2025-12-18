using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.SalaryStruct
{
    public class DynamicComponentSalaryRuleResponse
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }

        public bool ProrateByAttendance { get; set; }
        public string? NetSalaryRoundingPolicy { get; set; }
        public int? RoundingNearestValue { get; set; }
        public bool AllowNegativeSalary { get; set; }

        public int FullMonthDays { get; set; }
        public decimal MinHoursForFullDay { get; set; }
        public decimal MinHoursForHalfDay { get; set; }

        public List<SalaryComponentConfigResponse>? Components { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }

    public class SalaryComponentConfigResponse
    {
        public int Id { get; set; }
        public int RuleId { get; set; }
        public string? ComponentName { get; set; }
        public bool IsAttendanceSensitive { get; set; }
        public string? CalculationFormula { get; set; }

        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
