using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Employee
{
    public class EmployeePersonalDetailsResponse
    {
        public int EmployeePersonalDetailsId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime DateOfBirth { get; set; }
       
        public string FatherName { get; set; }
        public string? PAN { get; set; }
        public string? DifferentlyAbledType { get; set; }
        public string? PersonalEmailAddress { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PINCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public int compnayId { get; set; }
    }
}
