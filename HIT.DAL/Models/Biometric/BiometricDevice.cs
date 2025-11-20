using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Biometric
{
    public class BiometricDevice
    {
        public int DeviceId { get; set; }
        public string DeviceCode { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }  // Fingerprint, Face, Card, Hybrid
        public string Manufacturer { get; set; } // ZKTeco, eSSL, Mantra, Matrix, etc.
        public string ModelNumber { get; set; }
        public string SerialNumber { get; set; }
        public string IpAddress { get; set; }
        public int? Port { get; set; }
        public int? LocationId { get; set; }
        public string ConnectionType { get; set; } // TCP/IP, USB, Cloud, Serial
        public bool IsActive { get; set; }
        public DateTime? LastSyncTime { get; set; }
        public string ApiEndpoint { get; set; }
        public string ApiKey { get; set; }
        public int CompanyId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
