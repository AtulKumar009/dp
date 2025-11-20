using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy
{
    public class LeaveTypeLocationMappingDto
    {
        public int MappingId { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveName { get; set; } = string.Empty;

        public int WorkLocationId { get; set; }
        public string WorkLocationName { get; set; } = string.Empty;
        public int CompanyId { get; set; }

    }
}
