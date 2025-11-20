using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy
{
    public class LeaveTypeDepartmentMappingDetailsDto
    {
        public int MappingId { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveName { get; set; }
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public int CompanyId { get; set; }

    }
}
