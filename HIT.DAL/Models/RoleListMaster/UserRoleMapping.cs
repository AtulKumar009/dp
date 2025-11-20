using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.RoleListMaster
{
    public class UserRoleMapping
    {
        public int UserRoleMappingId { get; set; }
        public int UserId { get; set; }           
        public string UserName { get; set; } = string.Empty;
        public int RoleId { get; set; }           
        public string RoleName { get; set; } = string.Empty;
        public int CompanyId { get; set; }       
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public string AssignedBy { get; set; } = string.Empty;
    }
}
