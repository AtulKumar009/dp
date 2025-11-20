using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class SyncResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public DateTime SyncDateTime { get; set; }
        public int TotalLogsRetrieved { get; set; }
        public int ProcessedCount { get; set; }
        public int FailedCount { get; set; }
        public List<AttendanceProcessError> Errors { get; set; } = new List<AttendanceProcessError>();
    }
}
