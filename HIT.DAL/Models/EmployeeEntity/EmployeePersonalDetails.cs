using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.EmployeeEntity
{
    public class EmployeePersonalDetails
    {
        public int EmployeePersonalDetailsId { get; set; } // optional
        public int EmployeeId { get; set; }
        public DateTime DateOfBirth { get; set; }
       // public int? Age { get; set; }
        public string FatherName { get; set; } = string.Empty;
        public string? PAN { get; set; }
        public string? DifferentlyAbledType { get; set; }
        public string? PersonalEmailAddress { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PINCode { get; set; }
         public int CompanyId { get; set; }

    }
}
