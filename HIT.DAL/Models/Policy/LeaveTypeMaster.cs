using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Policy
{
    public class LeaveTypeMaster
    {
        [Key]
        public int LeaveTypeId { get; set; }
        public string LeaveName { get; set; }
        public string LeaveCode { get; set; }
        public bool IsPaid { get; set; }
        public bool IsCarryForwardAllowed { get; set; }
        public int MaxCarryForwardLimit { get; set; }
        public int MaxLeavesPerYear { get; set; }
        public int MinServiceMonthsRequired { get; set; } // NEW
        public bool AllowDuringNoticePeriod { get; set; } // NEW
        public bool AllowOnHolidays { get; set; }
        public bool AllowOnWeekends { get; set; }
        public bool AllowHalfDay { get; set; }
        public bool GenderSpecific { get; set; }
        public string? ApplicableGender { get; set; } // "Male", "Female", "Other", null = all
        public bool IsRoleRestricted { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? UpdatedBy { get; set; } // 👈 Make sure this exists
        public DateTime UpdatedOn { get; set; }

        public bool IsActive { get; set; }

        public int CompanyId { get; set; }
    }
}
