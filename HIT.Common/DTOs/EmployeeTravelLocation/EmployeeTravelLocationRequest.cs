using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeTravelLocation
{
    public class EmployeeTravelLocationRequest
    {
        // For trip start
        public double StartLatitude { get; set; }
        public double StartLongitude { get; set; }
        public string? StartAddress { get; set; }
        public DateTime StartDate { get; set; }

        // For trip end
        public double? EndLatitude { get; set; }
        public double? EndLongitude { get; set; }
        public DateTime? EndDate { get; set; }
        public string? EndAddress { get; set; }

        // Optional trip details
        public string? Purpose { get; set; }
        public string? DeviceInfo { get; set; }
        public string? IPAddress { get; set; }
    }
}
