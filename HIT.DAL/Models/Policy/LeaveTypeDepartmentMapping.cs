using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class LeaveTypeDepartmentMapping
    {
        public int MappingId { get; set; }
        public int LeaveTypeId { get; set; }   // FK
        public int DepartmentId { get; set; }  // FK
    }
}
