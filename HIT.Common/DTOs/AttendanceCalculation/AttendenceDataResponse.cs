using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.AttendanceCalculation
{
    public class AttendenceDataResponse
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public double? TotalHours { get; set; }
        public string Status { get; set; }
        public string WorkType { get; set; }
        public int? ShiftId { get; set; }
        public DateTime CreatedAt { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

    }
}
