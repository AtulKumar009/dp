using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class getLeaveTypeLocationMapping
    {
        public int MappingId { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveName { get; set; } = string.Empty;
        public int LocationId { get; set; }
        public string WorkLocationName { get; set; } = string.Empty;

        public int CompanyId { get; set; }
    }
}
