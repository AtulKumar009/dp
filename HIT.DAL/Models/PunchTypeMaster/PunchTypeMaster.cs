using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.PunchTypeMaster
{
    public class PunchTypeMaster
    {
        public int CreatedBy;

        public int PunchTypeId { get; set; }
        public int CompanyId { get; set; }   // 🔑 FK to CompanyMasters
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
