using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.RoleListMaster
{
    public class RolePermission :AuditInfo
    {
        public int RolePermissionId { get; set; }
        public int RoleId { get; set; }
        public int ModuleId { get; set; }

        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }

        public int CompanyId { get; set; }
      
    }
}
