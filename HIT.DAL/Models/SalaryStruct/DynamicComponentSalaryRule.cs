using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.SalaryStruct
{
    public class DynamicComponentSalaryRule
    {
        // -------------------------
        // Primary + Company Mapping
        // -------------------------
        public int? Id { get; set; }
        public int? CompanyId { get; set; }

        // -------------------------
        // Core Behavior
        // -------------------------
        public bool? ProrateByAttendance { get; set; }

        // Rounding: None, Up, Down, Nearest
        public string? NetSalaryRoundingPolicy { get; set; }

        // Works only when rounding policy = Nearest
        public int? RoundingNearestValue { get; set; }

        // Can salary go negative?
        public bool? AllowNegativeSalary { get; set; }

        // -------------------------
        // Attendance Reference
        // -------------------------
        public int? FullMonthDays { get; set; }
        public decimal? MinHoursForFullDay { get; set; }
        public decimal? MinHoursForHalfDay { get; set; }

        // -------------------------
        // Component Behavior (Dynamic)
        // -------------------------
        public List<SalaryComponentConfig>? Components { get; set; }

        // -------------------------
        // Audit Fields
        // -------------------------
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
