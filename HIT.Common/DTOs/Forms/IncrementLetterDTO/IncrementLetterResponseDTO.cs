using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Forms.IncrementLetterDTO
{
    public class IncrementLetterResponseDTO
    {
        public int IncrementId { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public DateTime DateOfJoining { get; set; }
        public decimal CurrentSalary { get; set; }
        public decimal IncrementAmount { get; set; }
        public decimal NewSalary { get; set; }
        public DateTime EffectiveFrom { get; set; }
        public string Reason { get; set; }
        public DateTime IssueDate { get; set; }
        public string TermsAndConditions { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CompanyId { get; set; }
        
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
}
