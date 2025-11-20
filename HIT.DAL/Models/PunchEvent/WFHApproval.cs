using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.PunchEvent
{
    public class WFHApproval
    {
        public int WFHApprovalId { get; set; }
        public int CompanyId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? ApprovedBy { get; set; }  // HR/Admin ID
        public int StatusId { get; set; }     // FK to StatusMaster
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
