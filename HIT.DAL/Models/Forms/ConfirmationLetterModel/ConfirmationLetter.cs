using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Forms.ConfirmationLetterModel
{
    public class ConfirmationLetter
    {
        public int ConfirmationId { get; set; }           // Unique ID for the letter
        public int EmployeeId { get; set; }               // Link to Employee Table
        public string EmployeeName { get; set; }          // Name of Employee
        public string Designation { get; set; }           // Job Title
        public string Department { get; set; }            // Department
        public DateTime DateOfJoining { get; set; }       // Employee’s Joining Date
        public DateTime ConfirmationDate { get; set; }    // Date when confirmation is given
        public string EmploymentType { get; set; }        // Permanent/Full-time/Part-time
        public string Remarks { get; set; }               // Additional notes if any
        public DateTime IssuedDate { get; set; }          // Date of issuing confirmation letter
        public string AuthorizedBy { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }


    }
}
