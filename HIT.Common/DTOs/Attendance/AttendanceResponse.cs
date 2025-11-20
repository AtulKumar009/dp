using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class AttendanceResponse
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public double? TotalHours { get; set; }
        public int DepartmentId { get; set; }
        public string Status { get; set; }
        public string WorkType { get; set; }
        public int? ShiftId { get; set; }
        public DateTime CreatedAt { get; set; }

        // Location information
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? AccuracyMeters { get; set; }
        public string? Source { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }
        public string? LocationType { get; set; }
        public string? DeviceInfo { get; set; }
        public string? IPAddress { get; set; }
        public DateTime? CapturedAt { get; set; }

        public string PunchType { get; set; }
        public int? DeviceId { get; set; }
        public string? VerificationMode { get; set; }
        public bool IsManual { get; set; }
    }

}
