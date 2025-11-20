using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.RoleListMaster
{
    public class RoleList
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }

        public string? Description { get; set; }
        public int CompanyId { get; set; }
        //createby

        public string CreatedBy { get; set; } = string.Empty;
    }
}
