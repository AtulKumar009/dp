using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class HolidayListMaster
    {
        public int HolidayId { get; set; }
        public string HolidayName { get; set; } = string.Empty;
        public DateTime HolidayDate { get; set; }
        public string HolidayType { get; set; } = string.Empty; // "Public", "Optional", etc.
        public bool IsOptional { get; set; }
        public bool IsRecurring { get; set; }
        public int WorkLocationId { get; set; } // FK to WorkLocation table
        public bool IsActive { get; set; }
        public bool IsRestricted { get; set; }
        public string? Description { get; set; }
        public int CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public int CompanyId { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? UpdatedOn { get; set; }
    }
}
