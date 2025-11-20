using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Attendance
{
    public class EmployeePersonalDetailsExcelDto
    {
        public string EmployeeCode { get; set; } = string.Empty; // key
        public string FullName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string FatherName { get; set; } = string.Empty;
        public string? PAN { get; set; }
        public string? DifferentlyAbledType { get; set; }
        public string? PersonalEmailAddress { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PINCode { get; set; }
    }

}
