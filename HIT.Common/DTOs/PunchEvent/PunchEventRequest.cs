using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.PunchEvent
{
    public class PunchEventRequest
    {
       // public int PunchEventId { get; set; }
        public int CompanyId { get; set; }
        public int EmployeeId { get; set; }
        public string PunchType { get; set; } = string.Empty; // IN / OUT / BREAK-IN / WFH_START
        public string Source { get; set; } = string.Empty;    // Mobile / Web / Biometric / Kiosk / API
        public string? DeviceId { get; set; }
        public string? DeviceModel { get; set; }
        public DateTime PunchTime { get; set; }
        public DateTime PunchDate => PunchTime.Date; // computed
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? DeviceIP { get; set; }
        public string? BiometricType { get; set; }   // Fingerprint / Face / Iris / None
        public string? BiometricHash { get; set; }
        public bool? BiometricVerified { get; set; }
        public double? FaceMatchScore { get; set; }
        public bool IsWFH { get; set; } = false;
        public int? WFHApprovalId { get; set; }
        public bool? GeoValid { get; set; }
        public bool? IpValid { get; set; }
        public string? ValidationReason { get; set; }
        public bool IsManual { get; set; } = false;
        public bool? ManualApproved { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedAt { get; set; }
        public string? ExtraJson { get; set; }
    }
}
