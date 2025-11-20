using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy.Work_Type
{
    public class EmploymentTypeMaster
    {
        public int EmploymentTypeId { get; set; }
        public string EmploymentTypeName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        public int CreatedBy { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int CompanyId { get; set; }

    }
}
