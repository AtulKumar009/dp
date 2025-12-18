using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Leave_Policy
{
    public class LeaveBlackoutDate
    {
        [Key] public int BlackoutId { get; set; }
        [Required] public int CompanyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public bool IsFullBlock { get; set; } = true; // true = no leave allowed, false = restricted (requires approval)
        [Column(TypeName = "nvarchar(max)")] public string ApplicableLeaveTypeIdsJson { get; set; } = "[]"; // empty => all
        [Column(TypeName = "nvarchar(max)")] public string ApplicableDepartmentIdsJson { get; set; } = "[]";
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
