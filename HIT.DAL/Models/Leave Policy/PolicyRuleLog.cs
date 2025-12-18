using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Leave_Policy
{
    public class PolicyRuleLog
    {
        [Key] public int PolicyRuleLogId { get; set; }
        public int CompanyId { get; set; }
        public int LeavePolicyId { get; set; }
        public int? PolicyRuleId { get; set; }
        public string EventType { get; set; } = string.Empty; // apply_leave, attendance_process, cron
        public int? EmployeeId { get; set; }
        public int? ReferenceId { get; set; } // e.g. ApplicationId or AttendanceRecordId
        [Column(TypeName = "nvarchar(max)")] public string ContextJson { get; set; } = "{}";
        [Column(TypeName = "nvarchar(max)")] public string ActionJson { get; set; } = "{}";
        public bool Matched { get; set; } = false;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
