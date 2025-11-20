using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeTravelLocation
{
    public class UpdateTravelLocationRequest
    {
        // Only update end values
        public double EndLatitude { get; set; }
        public double EndLongitude { get; set; }
        public string? EndAddress { get; set; }
        public DateTime EndDate { get; set; }
        public string? Purpose { get; set; }
        public string? DeviceInfo { get; set; }
        public string? IPAddress { get; set; }
    }
}
