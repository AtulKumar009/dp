using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class LeaveTypeRoleMapping
    {
        public int MappingId { get; set; }
        public int LeaveTypeId { get; set; }  // FK
        public int RoleId { get; set; }       // FK
    }
}
