using HIT.DAL.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class UpdateAttendanceRequest
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public string Status { get; set; }
        public string WorkType { get; set; }
        public int? ShiftId { get; set; }
        public string PunchTypeCode { get; set; }
        public int? DeviceId { get; set; }
        public string? VerificationMode { get; set; }
        public bool? IsManual { get; set; }
    }
}
