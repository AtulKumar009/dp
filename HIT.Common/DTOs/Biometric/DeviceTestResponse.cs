using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class DeviceTestResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string DeviceName { get; set; }
        public string IpAddress { get; set; }
        public int? Port { get; set; }
        public string ConnectionType { get; set; }
    }
}
