using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.DbRaw
{
    public class PayScheduleDbRaw
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WorkWeekDays { get; set; } // 👈 Raw string from DB
        public string SalaryBasedOn { get; set; }
        public int? OrganizationWorkingDays { get; set; }
        public string PayOnType { get; set; }
        public int? SpecificPayDay { get; set; }
        public DateTime FirstPayrollStartFrom { get; set; }
        public string PayFrequency { get; set; }
        public int CompanyId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
