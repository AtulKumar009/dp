using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class AttendanceWithLocationRequest
    {
        public CreateAttendanceRequest Attendance { get; set; }

        // Location properties matching your LocationModelRequest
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
        public string? Remarks { get; set; }
    }
}
