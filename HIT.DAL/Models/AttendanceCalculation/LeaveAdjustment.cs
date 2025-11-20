using System;
using System.Collections.Generic;

namespace HIT.DAL.Models.AttendanceCalculation
{
    public class LeaveAdjustment
    {
        public int LeaveAdjustmentId { get; set; }
        public int LeaveTypeId { get; set; }
        public double HoursAdjusted { get; set; }
        public int? LeavePolicyId { get; set; }
        public string? Remarks { get; set; }
        public int CompanyId { get; set; }
    }
}