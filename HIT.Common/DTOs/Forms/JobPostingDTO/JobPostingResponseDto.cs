using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Forms.JobPostingDTO
{
   
        public class JobPostingResponseDto
        {
            public int JobId { get; set; }
            public string JobTitle { get; set; } = string.Empty;
            public string? JobDescription { get; set; }
            public string? Location { get; set; }
            public string EmploymentType { get; set; } = string.Empty;
            public DateTime PostedOn { get; set; }
            public DateTime ClosingDate { get; set; }
            public bool IsActive { get; set; }
            public int CompanyId { get; set; }

            // Optional fields
            public string? ExperienceRequired { get; set; }
            public string? EducationRequired { get; set; }
            public string? SkillsRequired { get; set; }
            public string? Department { get; set; }
            public string? JobCategory { get; set; }
            public decimal? SalaryMin { get; set; }
            public decimal? SalaryMax { get; set; }
            public bool IsRemote { get; set; }
            public string? JobBenefits { get; set; }
            public string? Tags { get; set; }
            public int CreatedBy { get; set; }
       
        public DateTime CreatedOn { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }

    }

}
