using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Location
{
    public class LocationModelResponse
    {
        public int LocationId { get; set; }                // Primary Key
        public int? UserId { get; set; }                   // Linked user (optional, mask/omit if sensitive)
        public string? UserName { get; set; }              // User name (optional)

        // --- Geo Coordinates ---
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double? AccuracyMeters { get; set; }
        public string? Source { get; set; }

        // --- Address Information ---
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PostalCode { get; set; }

        // --- Metadata ---
        public string? LocationType { get; set; }
        public string? DeviceInfo { get; set; }
        public string? IPAddress { get; set; }
        public DateTime CapturedAt { get; set; }

        public int CompanyId { get; set; }

        // Optionally, include audit info if useful/verifiable for clients:
        public DateTime CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }

}
