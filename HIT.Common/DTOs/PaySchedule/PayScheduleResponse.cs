using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PaySchedule
{
    public class PayScheduleResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<string> WorkWeekDays { get; set; }
        public string SalaryBasedOn { get; set; }
        public int? OrganizationWorkingDays { get; set; }
        public string PayOnType { get; set; }
        public int? SpecificPayDay { get; set; }
        public DateTime FirstPayrollStartFrom { get; set; }
        public string PayFrequency { get; set; }
        public int CompanyId { get; set; }
        public int CreatedBy { get; set; }


    }
}
