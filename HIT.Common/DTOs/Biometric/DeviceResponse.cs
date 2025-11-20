using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class DeviceResponse
    {
        public int DeviceId { get; set; }
        public string DeviceCode { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        public string Manufacturer { get; set; }
        public string ModelNumber { get; set; }
        public string IpAddress { get; set; }
        public int? Port { get; set; }
        public string ConnectionType { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastSyncTime { get; set; }
    }
}
