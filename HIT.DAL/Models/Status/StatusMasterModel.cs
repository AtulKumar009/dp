using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Status
{
    public class StatusMasterModel
    {
        public int StatusId { get; set; }
        public int CompanyId { get; set; }
        public string StatusName { get; set; } = null!;
        public string? StatusCode { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
