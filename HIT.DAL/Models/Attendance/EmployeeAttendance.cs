using HIT.DAL.Models.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Attendance
{
    public class EmployeeAttendance :AuditInfo
    {
        [Key]
        public int AttendanceId { get; set; }

        public int EmployeeId { get; set; } 
        public int? ShiftId { get; set; }  

        public DateTime AttendanceDate { get; set; }

        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }

        public double? TotalHours { get; set; }

        public string Status { get; set; }    
        public string WorkType { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public int CompanyId { get; set; }
        public string PunchType { get; set; }
        public int? DeviceId { get; set; }
        public string? VerificationMode { get; set; }
        public bool IsManual { get; set; }


    }
}
