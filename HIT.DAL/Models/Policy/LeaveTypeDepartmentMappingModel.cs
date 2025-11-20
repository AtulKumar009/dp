using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class LeaveTypeDepartmentMappingModel
    {
        public int CompanyId;

        public int MappingId { get; set; }
        public int LeaveTypeId { get; set; }
        public int DepartmentId { get; set; }
        public string LeaveName { get; set; }
        public string Name { get; set; }
    }
}
