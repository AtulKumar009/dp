using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Location
{
    public class LocationModelRequest
    {
        // --- Geo Coordinates (Required) ---
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double? AccuracyMeters { get; set; }
        public string? Source { get; set; }   // "GPS", "WiFi", "IP"

        // --- Address Information (Optional, useful if frontend reverse-geocodes) ---
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }

        // --- Metadata ---
        public string? LocationType { get; set; }     // "CheckIn", "CheckOut", "Delivery", etc.
        public string? DeviceInfo { get; set; }       // User agent/mobile info
        public string? IPAddress { get; set; }        // Can be auto-captured on backend
        public DateTime? CapturedAt { get; set; }     // Optionally allow phone-captured time

        // --- You can add any custom tags or remarks from the client ---
        public string? Remarks { get; set; }

        // DO NOT include UserId, UserName, CompanyId, CreatedBy, etc. in the request;
        // set them by middleware/service layer using token/context info.
    }
}
