using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.StatusMaster
{
    public class StatusMasterRequest
    {
        //public int StatusId { get; set; }
        //public int CompanyId { get; set; }
        public string StatusName { get; set; } = null!;
        public string? StatusCode { get; set; }
       
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        //public DateTime? UpdatedOn { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
