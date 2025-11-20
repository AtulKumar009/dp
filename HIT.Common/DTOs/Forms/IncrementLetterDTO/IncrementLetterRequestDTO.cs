using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Forms.IncrementLetterDTO
{
    public class IncrementLetterRequestDTO
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public DateTime DateOfJoining { get; set; }
        public decimal CurrentSalary { get; set; }        // Old salary
        public decimal IncrementAmount { get; set; }      // Amount of increment
        public DateTime EffectiveFrom { get; set; }       // When new salary applies
        public string Reason { get; set; }                // Optional reason
        public DateTime IssueDate { get; set; }           // Letter issue date
        public string TermsAndConditions { get; set; }
    }
}
