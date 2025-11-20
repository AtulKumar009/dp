using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class RegisterDeviceRequest
    {
        public string DeviceCode { get; set; }
        public string DeviceName { get; set; }
        public string DeviceType { get; set; }
        public string Manufacturer { get; set; }
        public string ModelNumber { get; set; }
        public string SerialNumber { get; set; }
        public string IpAddress { get; set; }
        public int? Port { get; set; }
        public int? LocationId { get; set; }
        public string ConnectionType { get; set; }
        public string ApiEndpoint { get; set; }
        public string ApiKey { get; set; }
    }

}
