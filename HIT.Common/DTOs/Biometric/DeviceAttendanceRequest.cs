using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class DeviceAttendanceRequest
    {
        [Required]
        public string DeviceCode { get; set; }

        [Required]
        public string PayCode { get; set; }

        [Required]
        public DateTime PunchDateTime { get; set; }

        public string PunchType { get; set; }  // IN/OUT or leave null for auto-toggle

        public string VerificationMode { get; set; }

        public int? VerificationState { get; set; }

        public int? WorkCode { get; set; }

        public string DeviceSerialNumber { get; set; }
    }
}
