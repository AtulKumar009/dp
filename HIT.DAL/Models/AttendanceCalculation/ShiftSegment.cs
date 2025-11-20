using System;
using System.Collections.Generic;

namespace HIT.DAL.Models.AttendanceCalculation
{
    public class ShiftSegment
    {
        public  int ShiftSegmentId { get; set; }
        public int AttendanceRecordId { get; set; }
        public int? ShiftId { get; set; }
        public TimeSpan? ShiftStart { get; set; }
        public TimeSpan? ShiftEnd { get; set; }
        public TimeSpan? CoreStart { get; set; }
        public TimeSpan? CoreEnd { get; set; }
        public int CompanyId { get; set; }
        public int LateMinutes { get; set; }
        public int EarlyLeaveMinutes { get; set; }
        public int OTMinutes { get; set; }
        public bool CoreHoursViolated { get; set; }

        public int? OTPolicyId { get; set; }
        public int? LatePolicyId { get; set; }
        public int? ShiftAllowancePolicyId { get; set; }

        public string? Remarks { get; set; }
        public Dictionary<string, object> AdditionalMetadata { get; set; } = new();

      
    }
}