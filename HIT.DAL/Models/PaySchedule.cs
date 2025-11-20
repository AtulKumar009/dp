using System;
using System.Collections.Generic;

namespace HIT.DAL.Models
{
    public class PaySchedule
    {
        public int Id { get; set; }

        public string Name { get; set; } // Ex: Monthly Pay, Biweekly Pay

        public List<string> WorkWeekDays { get; set; } = new List<string>(); // ["Mon", "Tue", ...]

        public string SalaryBasedOn { get; set; } // "ActualDaysInMonth" or "OrganizationWorkingDays"

        public int? OrganizationWorkingDays { get; set; }

        public string PayOnType { get; set; } // "LastWorkingDay" or "SpecificDay"

        public int? SpecificPayDay { get; set; }

        public DateTime FirstPayrollStartFrom { get; set; }

        public string PayFrequency { get; set; } // Monthly / Weekly / Biweekly

        // ===== Tenant Fields =====
        public int CompanyId { get; set; } // mandatory
        public int CreatedBy { get; set; } // user who created
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
