using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Biometric
{
    public class AttendanceRaw
    {
        public long RawLogId { get; set; }
        public int DeviceId { get; set; }
        public string PayCode { get; set; }
        public DateTime PunchDateTime { get; set; }
        public string PunchType { get; set; }  // IN/OUT or null
        public string VerificationMode { get; set; }
        public int? VerificationState { get; set; }
        public int? WorkCode { get; set; }
        public bool IsProcessed { get; set; }
        public int? ProcessedAttendanceId { get; set; }
        public DateTime ReceivedDateTime { get; set; }
        public string DeviceResponse { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime? ProcessedDateTime { get; set; }
        public int CompanyId { get; set; }
    }
}
