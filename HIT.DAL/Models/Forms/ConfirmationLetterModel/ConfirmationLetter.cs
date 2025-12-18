using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Forms.ConfirmationLetterModel
{
    public class ConfirmationLetter
    {
        public int ConfirmationId { get; set; }      // Primary Key
        public int EmployeeId { get; set; }          // Link to Employee
        public string EmployeeName { get; set; }     // Employee Name
        public string? Email { get; set; }
        public string Designation { get; set; }      // Job Title
        public DateTime DateOfJoining { get; set; }  // Joining Date
        public DateTime ConfirmationDate { get; set; } // Date of Confirmation
        public string EmploymentType { get; set; }   // Permanent / Full-Time / Part-Time
        public string AuthorizedBy { get; set; }     // Person authorizing
        public int CompanyId { get; set; }           // Company Link
        public string? Remarks { get; set; }         // Optional remarks
        public string? PdfUrl { get; set; }          // Generated PDF URL
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

    }
}
