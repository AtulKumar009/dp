using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Biometric
{
    public class EmployeeBiometricMapping
    {
        public int MappingId { get; set; }
        public int EmployeeId { get; set; }
        public int DeviceId { get; set; }
        public string PayCode { get; set; }  // Maps to your EmployeeCode
        public string BiometricUserId { get; set; }
        public bool IsEnrolled { get; set; }
        public DateTime? EnrollmentDate { get; set; }
        public string EnrollmentType { get; set; } // Fingerprint, Face, Card
        public int? FingerIndex { get; set; } // Which finger (0-9)
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Notes { get; set; }
    }
}
