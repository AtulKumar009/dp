using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Forms.ExperienceLetterModel
{
    public class  ExperienceLetter
    {
        public int ExperienceLetterId { get; set; }

        // Organization
        public string OrganizationName { get; set; }
        public string OrganizationAddress { get; set; }

        // Employee
        public string EmployeeName { get; set; }
        public string FatherName { get; set; }   // optional
        public string Designation { get; set; }
        public string Department { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Letter details
        public DateTime IssueDate { get; set; }  // Date of issuing the letter
        public string Remark { get; set; }
        public string ClosingRemark { get; set; }
        public string FinalWish { get; set; }    // optional
        public  int CompanyId { get; set; }

        // Signature
        public string AuthorizedPersonName { get; set; }
        public string AuthorizedDesignation { get; set; }
        public string DigitalSignatureUrl { get; set; } // Cloudinary URL
        public string CompanyLogoUrl { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

}
