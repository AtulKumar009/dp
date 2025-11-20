using System;

namespace HIT.Common.DTOs.Forms.NominationDeclarationDTO
{
    public class NominationDeclarationResponseDTO
    {
        public int DeclarationId { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public DateTime DateOfJoining { get; set; }

        // Nominee Details
        public string NomineeName { get; set; }
        public string Relationship { get; set; }
        public DateTime NomineeDOB { get; set; }
        public string NomineeAddress { get; set; }
        public string NomineeContact { get; set; }

        // Company Details
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }

        // Nomination Details
        public string BenefitType { get; set; }
        public decimal NomineeSharePercentage { get; set; }

        // Declaration
        public DateTime DeclarationDate { get; set; }
        public string EmployeeSignature { get; set; }

        // Audit Info
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}
