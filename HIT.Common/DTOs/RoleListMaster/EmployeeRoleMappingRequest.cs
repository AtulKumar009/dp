using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.RoleListMaster
{
    public class EmployeeRoleMappingRequest
    {
      
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        
    }
}
