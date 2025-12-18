using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.DAL.Models.Forms.RelievingLetterModel
{
    public class RelievingLetter
    {
        [Key]
        public int RelievingId { get; set; }

        // 👤 Employee Info
        [Required]
        public int EmployeeId { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Email { get; set; } = null!;

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(100)]
        public string? Designation { get; set; }

        // 📅 Employment Dates
        [Required]
        public DateTime DateOfJoining { get; set; }

        [Required]
        public DateTime LastWorkingDay { get; set; }

        // 📝 Letter Content
        public string? ReasonForLeaving { get; set; }
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        public string? TermsAndConditions { get; set; }

        // 📎 PDF URL
        [MaxLength(500)]
        public string? PdfUrl { get; set; }

        // 🏢 Tenant / Audit
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
