using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Forms.JobPostingModel
{
    public class JobPosting
    {
        public int JobId { get; set; }                 // PK, auto-increment
        public string JobTitle { get; set; }           // e.g., "Backend Developer"
        public string JobDescription { get; set; }     // Role responsibilities, etc.
        public string Location { get; set; }           // e.g., "Remote", "Delhi"
        public DateTime PostedOn { get; set; }         // Date job was posted
        public DateTime ClosingDate { get; set; }      // Application deadline
        public bool IsActive { get; set; }             // Whether job is open
        public int CreatedBy { get; set; }             // HR/Admin user ID
        public DateTime CreatedOn { get; set; }        // Created timestamp
        public int CompanyId { get; set; }             // FK to Company table

        // Additional fields
        public string EmploymentType { get; set; }     // Full-time, Part-time, Internship
        public string ExperienceRequired { get; set; } // e.g., "2-5 years"
        public string EducationRequired { get; set; }  // e.g., "B.Tech", "MBA"
        public string SkillsRequired { get; set; }     // Comma-separated skills
        public string Department { get; set; }         // Department name
        public string JobCategory { get; set; }        // e.g., "IT", "HR"
        public decimal? SalaryMin { get; set; }        // Minimum salary
        public decimal? SalaryMax { get; set; }        // Maximum salary
        public bool IsRemote { get; set; }             // Remote work option
        public string JobBenefits { get; set; }        // Benefits offered
        public string Tags { get; set; }               // Tags or keywords
        
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

}
