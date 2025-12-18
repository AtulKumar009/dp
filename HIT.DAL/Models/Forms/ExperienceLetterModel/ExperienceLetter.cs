using System;
using System.ComponentModel.DataAnnotations;

namespace HIT.DAL.Models.Forms.ExperienceLetterModel
{
    public class ExperienceLetter
    {
        [Key]
        public int ExperienceLetterId { get; set; }

        // 👤 Employee Info
        [Required]
        public int EmployeeId { get; set; }

        [Required, MaxLength(200)]
        public string EmployeeName { get; set; } = null!;

        [MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? FatherName { get; set; }

        [MaxLength(100)]
        public string? Designation { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        // 📅 Employment Period
        [Required]
        public DateTime DateOfJoining { get; set; }

        [Required]
        public DateTime LastWorkingDay { get; set; }

        // 📝 Letter Content
        public string? Remarks { get; set; }

        public string? ClosingRemarks { get; set; }

        public string? FinalWish { get; set; }

        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        // 🖊️ Authorized Signatory
        [MaxLength(200)]
        public string? AuthorizedPersonName { get; set; }

        // 📎 PDF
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
