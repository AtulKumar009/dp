using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class LeaveTypeRoleMappingViewModel
    {
        public int MappingId { get; set; }
        public int LeaveTypeId { get; set; }
        public string LeaveTypeName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
