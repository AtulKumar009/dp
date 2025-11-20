using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class AttendanceProcessError
    {
        public string PayCode { get; set; }
        public DateTime PunchDateTime { get; set; }
        public string ErrorReason { get; set; }
    }
}
