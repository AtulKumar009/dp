using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class BulkDeviceAttendanceRequest
    {
        [Required]
        public string DeviceCode { get; set; }

        [Required]
        public DeviceAttendanceRequest[] AttendanceLogs { get; set; }

        public DateTime SyncDateTime { get; set; }
    }
}
