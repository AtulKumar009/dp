using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PaySchedule
{
    public class PayScheduleExcelDTO
    {
        public string Name { get; set; }
        public string WorkWeekDays { get; set; } // Stored as CSV in Excel
        public string SalaryBasedOn { get; set; }
        public int? OrganizationWorkingDays { get; set; }
        public string PayOnType { get; set; }
        public int? SpecificPayDay { get; set; }
        public string FirstPayrollStartFrom { get; set; }
        public string PayFrequency { get; set; }
    }

}
