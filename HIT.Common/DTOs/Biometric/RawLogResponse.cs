using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class RawLogResponse
    {
        public long RawLogId { get; set; }
        public string DeviceCode { get; set; }
        public string DeviceName { get; set; }
        public string PayCode { get; set; }
        public DateTime PunchDateTime { get; set; }
        public string PunchType { get; set; }
        public string VerificationMode { get; set; }
        public bool IsProcessed { get; set; }
        public int? ProcessedAttendanceId { get; set; }
        public DateTime ReceivedDateTime { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime? ProcessedDateTime { get; set; }
    }
}
