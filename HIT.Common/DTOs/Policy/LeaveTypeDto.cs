using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy
{
    public class LeaveTypeDto
    {
        public int? LeaveTypeId { get; set; }
        public string LeaveName { get; set; }
        public string LeaveCode { get; set; }
        public bool IsPaid { get; set; }
        public bool IsCarryForwardAllowed { get; set; }
        public int? MaxCarryForwardLimit { get; set; }
        public int? MaxLeavesPerYear { get; set; }
        public int? MinServiceMonthsRequired { get; set; }
        public bool AllowDuringNoticePeriod { get; set; }
        public bool AllowOnHolidays { get; set; }
        public bool AllowOnWeekends { get; set; }
        public bool AllowHalfDay { get; set; }
        public bool GenderSpecific { get; set; }
        public string? ApplicableGender { get; set; }
        public bool IsRoleRestricted { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; } // Ensure this exists for updates   
        public DateTime UpdatedOn { get; set; }
        public int CompanyId { get; set; }
    }
}
