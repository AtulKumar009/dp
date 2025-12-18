using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.Work_Type
{
    public class EmploymentTypeMaster :AuditInfo
    {
        public int EmploymentTypeId { get; set; }
        public string EmploymentTypeName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

      


      
        public int CompanyId { get; set; }

    }
}
