using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.EmployeeTravelLocation
{
    public class EmployeeTravelLocationResponse
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } // Join with employee table on reading
        public double StartLatitude { get; set; }
        public double StartLongitude { get; set; }
        public string? StartAddress { get; set; }
        public DateTime StartDate { get; set; }
        public double? EndLatitude { get; set; }
        public double? EndLongitude { get; set; }
        public DateTime? EndDate { get; set; }
        public string? EndAddress { get; set; }
        public string? Purpose { get; set; }
        public string? DeviceInfo { get; set; }
        public string? IPAddress { get; set; }
        public int CompanyId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
