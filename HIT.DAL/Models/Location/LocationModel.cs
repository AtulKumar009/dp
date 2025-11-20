using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Location
{
    public class LocationModel :AuditInfo
    {
        public int LocationId { get; set; }                // Primary Key

        // --- User Information ---
        public int? UserId { get; set; }                   // Linked user (optional)
        public string? UserName { get; set; }              // Optional user name

        // --- Geo Coordinates ---
        public double Latitude { get; set; }               // Latitude in decimal degrees
        public double Longitude { get; set; }              // Longitude in decimal degrees
        public double? AccuracyMeters { get; set; }        // GPS accuracy (optional, from frontend)
        public string? Source { get; set; }                // Source: "GPS", "WiFi", or "IP"

        // --- Address Information ---
        public string? Address { get; set; }               // Full address string
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }

        // --- Metadata ---
        public string? LocationType { get; set; }          // e.g. "CheckIn", "CheckOut", "Delivery", etc.
        public string? DeviceInfo { get; set; }            // Browser or mobile device info
        public string? IPAddress { get; set; }             // Captured client IP address
        public DateTime CapturedAt { get; set; } = DateTime.UtcNow;   // When location was captured

        public int CompanyId { get; set; }
      
    }
}
