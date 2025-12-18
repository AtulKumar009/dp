using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Attendance
{
    public class AttendanceLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime PunchTime { get; set; }
        public string Mode { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string DeviceSN { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
