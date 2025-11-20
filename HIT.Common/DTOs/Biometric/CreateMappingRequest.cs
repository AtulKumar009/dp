using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Biometric
{
    public class CreateMappingRequest
    {
        public int EmployeeId { get; set; }
        public int DeviceId { get; set; }
        public string PayCode { get; set; }
        public bool IsEnrolled { get; set; }
        public string EnrollmentType { get; set; }
        public int? FingerIndex { get; set; }
        public string Notes { get; set; }
    }

}
