using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy
{
    public class HolidayListDto
    {
        public string HolidayName { get; set; } = string.Empty;
        public DateTime HolidayDate { get; set; }
        public string HolidayType { get; set; } = string.Empty;
        public bool IsOptional { get; set; }
        public bool IsRecurring { get; set; }
        public string WorkLocationName { get; set; } = string.Empty; // <-- name instead of ID
        public bool IsActive { get; set; }
        public bool IsRestricted { get; set; }
        public string? Description { get; set; }
    }
}
