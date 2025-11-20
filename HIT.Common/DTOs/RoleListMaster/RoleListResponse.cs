using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.RoleListMaster
{
    public class RoleListResponse

    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }

        public string? Description { get; set; }
        public int CompanyId { get; set; }
        public string CreatedBy { get; set; } = string.Empty;   
        //createby


    }
}
